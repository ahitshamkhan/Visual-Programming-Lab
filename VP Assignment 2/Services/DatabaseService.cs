
using MySql.Data.MySqlClient;
using NADRA_CitizenSystem.Models;

namespace NADRA_CitizenSystem.Services
{
  public static class DatabaseService
  {
    private static readonly string connectionString =
        "Server=localhost;" +
        "Port=3306;" +
        "Database=NADRA_CitizenDB;" +
        "User ID=root;" +
        "Password=8787;";

    public static MySqlConnection GetConnection()
    {
      return new MySqlConnection(connectionString);
    }

    public static bool TestConnection()
    {
      using var connection = GetConnection();
      connection.Open();
      if (connection.State != System.Data.ConnectionState.Open)
      {
        return false;
      }

      EnsureSchema(connection);
      return true;
    }

    public static void SaveCitizen(
        string cnic,
        string fullName,
        string province,
        string status)
    {
      SaveCitizen(new Citizen
      {
        CNIC = cnic,
        FullName = fullName,
        Province = province,
        Address = "",
        Gender = "Not specified",
        MaritalStatus = "Prefer not to say"
      });
    }

    public static void SaveCitizen(Citizen citizen)
    {
      using var connection = GetConnection();
      connection.Open();
      EnsureSchema(connection);

      using var command = connection.CreateCommand();
      command.CommandText = """
        INSERT INTO Citizens
          (CNIC, FullName, FatherName, DateOfBirth, Gender, Address, Province, MaritalStatus, PhotoPath)
        VALUES
          (@cnic, @fullName, @fatherName, @dateOfBirth, @gender, @address, @province, @maritalStatus, @photoPath)
        ON DUPLICATE KEY UPDATE
          FullName = @fullName,
          FatherName = @fatherName,
          DateOfBirth = @dateOfBirth,
          Gender = @gender,
          Address = @address,
          Province = @province,
          MaritalStatus = @maritalStatus,
          PhotoPath = @photoPath;
        """;
      command.Parameters.AddWithValue("@cnic", citizen.CNIC);
      command.Parameters.AddWithValue("@fullName", citizen.FullName);
      command.Parameters.AddWithValue("@fatherName", citizen.FatherName);
      command.Parameters.AddWithValue("@dateOfBirth", citizen.DateOfBirth);
      command.Parameters.AddWithValue("@gender", citizen.Gender);
      command.Parameters.AddWithValue("@address", citizen.Address);
      command.Parameters.AddWithValue("@province", citizen.Province);
      command.Parameters.AddWithValue("@maritalStatus", citizen.MaritalStatus);
      command.Parameters.AddWithValue("@photoPath", (object?)citizen.PhotoPath ?? DBNull.Value);
      command.ExecuteNonQuery();
    }

    private static void EnsureSchema(MySqlConnection connection)
    {
      using var command = connection.CreateCommand();
      command.CommandText = """
                CREATE TABLE IF NOT EXISTS Citizens (
                    CitizenId INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
                    CNIC VARCHAR(20) NOT NULL UNIQUE,
                    FullName VARCHAR(150) NOT NULL,
                    FatherName VARCHAR(150) NOT NULL,
                    DateOfBirth DATE NOT NULL,
                    Gender VARCHAR(30) NOT NULL,
                    Address VARCHAR(255) NOT NULL,
                    Province VARCHAR(100) NOT NULL,
                    MaritalStatus VARCHAR(50) NOT NULL,
                    PhotoPath VARCHAR(500) NULL,
                    CreatedAt TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
                );
                """;
      command.ExecuteNonQuery();
    }
  }
}
