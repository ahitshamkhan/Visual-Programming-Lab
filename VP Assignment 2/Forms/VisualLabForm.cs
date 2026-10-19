using System.Drawing;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using NADRA_CitizenSystem.UI;

namespace NADRA_CitizenSystem.Forms;

public sealed class VisualLabForm : Form
{
    private readonly PictureBox _original = new() { SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.FromArgb(238, 242, 247), BorderStyle = BorderStyle.FixedSingle };
    private readonly PictureBox _processed = new() { SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.FromArgb(238, 242, 247), BorderStyle = BorderStyle.FixedSingle };
    private readonly Label _status = UiTheme.Label("No image loaded. Open a sample image to preview it.", 9);
    private string? _path;

    public VisualLabForm()
    {
        BackColor = UiTheme.Canvas;
        Padding = new Padding(0);
        Build();
    }

    private void Build()
    {
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Color.Transparent };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 106));
        Controls.Add(layout);

        var intro = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        intro.Controls.Add(new Label { Text = "Image processing workspace", AutoSize = true, Font = UiTheme.Font(13, FontStyle.Bold), ForeColor = UiTheme.Text, Location = new System.Drawing.Point(0, 3), BackColor = Color.Transparent });
        intro.Controls.Add(new Label { Text = "Apply OpenCV effects and save the processed image.", AutoSize = true, Font = UiTheme.Font(9), ForeColor = UiTheme.Muted, Location = new System.Drawing.Point(1, 30), BackColor = Color.Transparent });
        layout.Controls.Add(intro, 0, 0);

        var previews = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, BackColor = Color.Transparent, Padding = new Padding(0, 0, 10, 8) };
        previews.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); previews.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        previews.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); previews.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        previews.Controls.Add(UiTheme.Label("ORIGINAL IMAGE", 9, FontStyle.Bold), 0, 0);
        previews.Controls.Add(UiTheme.Label("PROCESSED PREVIEW", 9, FontStyle.Bold), 1, 0);
        previews.Controls.Add(_original, 0, 1); previews.Controls.Add(_processed, 1, 1);
        layout.Controls.Add(previews, 0, 1);

        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = true, BackColor = Color.White, Padding = new Padding(12) };
        var load = UiTheme.Button("Load image"); load.Click += (_, _) => LoadImage();
        var gray = UiTheme.Button("Grayscale"); gray.Click += (_, _) => PreviewEffect("Grayscale");
        var blur = UiTheme.Button("Blur"); blur.Click += (_, _) => PreviewEffect("Blur");
        var edges = UiTheme.Button("Edge detection"); edges.Click += (_, _) => PreviewEffect("Edge detection");
        var save = UiTheme.Button("Save result"); save.Click += (_, _) => SavePreview();
        actions.Controls.AddRange([load, gray, blur, edges, save, _status]);
        layout.Controls.Add(actions, 0, 2);
    }

    private void LoadImage()
    {
        using var dialog = new OpenFileDialog { Filter = "Image files|*.png;*.jpg;*.jpeg;*.bmp", Title = "Choose sample image" };
        if (dialog.ShowDialog() != DialogResult.OK) return;
        try
        {
            using var stream = File.OpenRead(dialog.FileName);
            using var temp = Image.FromStream(stream);
            _original.Image?.Dispose();
            _original.Image = new Bitmap(temp);
            _processed.Image?.Dispose();
            _processed.Image = null;
            _path = dialog.FileName;
            _status.Text = "Image loaded. Choose an OpenCV effect.";
        }
        catch (Exception ex) { MessageBox.Show($"Could not load image: {ex.Message}"); }
    }

    private void PreviewEffect(string effect)
    {
        if (_original.Image is null) { MessageBox.Show("Load an image first."); return; }

        try
        {
            using var source = BitmapConverter.ToMat((Bitmap)_original.Image);
            using var result = new Mat();

            switch (effect)
            {
                case "Grayscale":
                    Cv2.CvtColor(source, result, ColorConversionCodes.BGR2GRAY);
                    break;
                case "Blur":
                    Cv2.GaussianBlur(source, result, new OpenCvSharp.Size(15, 15), 0);
                    break;
                case "Edge detection":
                    using (var gray = new Mat())
                    {
                        Cv2.CvtColor(source, gray, ColorConversionCodes.BGR2GRAY);
                        Cv2.Canny(gray, result, 80, 160);
                    }
                    break;
                default:
                    return;
            }

            _processed.Image?.Dispose();
            _processed.Image = BitmapConverter.ToBitmap(result);
            _status.Text = $"{effect} applied with OpenCV.";
        }
        catch (Exception ex)
        {
            _status.Text = "OpenCV processing failed.";
            MessageBox.Show($"Could not process image: {ex.Message}", "OpenCV error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SavePreview()
    {
        if (_processed.Image is null) { MessageBox.Show("Apply an OpenCV effect before saving the result."); return; }
        using var dialog = new SaveFileDialog { Filter = "PNG image|*.png|JPEG image|*.jpg", FileName = "processed-image.png" };
        if (dialog.ShowDialog() == DialogResult.OK) _processed.Image.Save(dialog.FileName);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { _original.Image?.Dispose(); _processed.Image?.Dispose(); }
        base.Dispose(disposing);
    }
}
