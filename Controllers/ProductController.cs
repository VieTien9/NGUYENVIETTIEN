using NGUYENVIETTIEN.Models;
using Microsoft.AspNetCore.Mvc;

namespace NGUYENVIETTIEN.Controllers
{
    public class ProductController : Controller
    {
        private static List<Product> _products = new List<Product>
        {
            new Product { Id = 1, Name ="laptop", Price = 1500, Description = "powerful laptop"},
            new Product { Id = 2, Name ="Mouse", Price = 25, Description = "Wireless mouse"},
            new Product { Id = 3, Name ="keyboard", Price = 50, Description = "Mechanical keyboard"},
        };
        public IActionResult Index()
        {
            return View(_products);
        }
        public IActionResult Details(int id)
        {
            var Product = _products.FirstOrDefault(p => p.Id == id);
            if (Product == null)
                return NotFound();

            return View(Product);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product newProduct)
        {
            newProduct.Id = _products.Max(p => p.Id) + 1;
            _products.Add(newProduct);

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Edit(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();
            return View(product);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Product updatedProduct)
        {
            var product = _products.FirstOrDefault(p => p.Id == updatedProduct.Id);
            if (product == null)
                return NotFound();
            product.Name = updatedProduct.Name;
            product.Price = updatedProduct.Price;
            product.Description = updatedProduct.Description;

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();
            return View(product);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();
            _products.Remove(product);
            return RedirectToAction(nameof(Index));
        }
    }
}