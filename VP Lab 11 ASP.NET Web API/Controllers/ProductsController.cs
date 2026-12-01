using Microsoft.AspNetCore.Mvc;
using VP_lab_11_MVP_WEB_API.Models;

namespace VP_lab_11_MVP_WEB_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController: ControllerBase
    {
        private static List<Product> _products = new()
        {
            new Product { Id = 1, Name = "Laptop", Price = 950 },
            new Product { Id = 2, Name = "Mouse", Price = 15 }
        };


        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_products);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            product.Id = _products.Any()
                ? _products.Max(p => p.Id) + 1
                : 1;

            _products.Add(product);

            return CreatedAtAction(
                nameof(GetById),
                new { id = product.Id },
                product
            );
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Product updated)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            product.Name = updated.Name;
            product.Price = updated.Price;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            _products.Remove(product);

            return NoContent();
        }

        [HttpPatch("{id}")]
        public IActionResult Patch(int id, ProductPatchRequest updated)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            if (updated.Name != null)
            {
                product.Name = updated.Name;
            }

            if (updated.Price.HasValue)
            {
                product.Price = updated.Price.Value;
            }

            return Ok(product);
        }
    }
}
