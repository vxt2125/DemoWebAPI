using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using ProductAPI.Models;
using System.Linq;

namespace ProductAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private static List<Product> products = new List<Product>()
        {
            new Product {Id = 1, Name = "Nike", Price = 100},
            new Product {Id = 2, Name = "Adidas", Price = 200 }
        };

        // Get: api/product
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(products);
        }

        //Get: api/product/1
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound("Không tìm thấy sản phẩm");
            }
            return Ok(product);
        }

        //POST: api/product
        [HttpPost]
        public IActionResult Create(Product product)
        {
            products.Add(product);
            return Ok("Thêm thành công");
        }

        //PUT: api/product/1
        [HttpPut("{id}")]
        public IActionResult Update(int id, Product upadatedProduct)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound("Không tìm thầy sản phẩm");
            }
            product.Id = upadatedProduct.Id;
            product.Name = upadatedProduct.Name;
            product.Price = upadatedProduct.Price;
            return Ok("Cập nhật thành công");
        }

        //DELETE: api/product/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound("Không tìm thấy sản phẩm");
            }
            products.Remove(product);
            return Ok("Xóa thành công");
        }
    }
}
