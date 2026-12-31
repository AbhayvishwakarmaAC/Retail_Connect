
using Microsoft.AspNetCore.Mvc;
using RetailConnect.Data;
using RetailConnect.Models;

namespace RetailConnect.Controllers
{
    public class ShopkeeperController : Controller
    {
        private readonly AppDbContext _context;

        // Constructor - Dependency Injection
        public ShopkeeperController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Dashboard
        public IActionResult Dashboard()
        {
            return View();
        }

        // 2. Display Add Product page
        [HttpGet]
        public IActionResult AddProduct()
        {
            return View();
        }

        // 3. Save Product
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddProduct(Products product, IFormFile? ImageFile)
        {
            // Upload product image
            if (ImageFile != null && ImageFile.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    ImageFile.CopyTo(ms);
                    product.Image = ms.ToArray();
                }

                ModelState.Remove("Image");
            }
            else
            {
                ModelState.AddModelError("Image", "Please upload an image.");
            }

            // Check validation
            if (!ModelState.IsValid)
            {
                return View(product);
            }

            // Save product
            _context.Products.Add(product);
            _context.SaveChanges();

            return RedirectToAction("Dashboard");
        }

        // 4. Display All Products
        [HttpGet]
        public IActionResult Products()
        {
            var products = _context.Products.ToList();

            return View(products);
        }

        // 5. Display Edit Product page
        [HttpGet]
        public IActionResult EditProduct(int id)
        {
            var product = _context.Products.Find(id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // 6. Update Product
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditProduct(Products product, IFormFile? ImageFile)
        {
            var existingProduct = _context.Products.Find(product.Id);

            if (existingProduct == null)
            {
                return NotFound();
            }

            // Image is optional during edit
            ModelState.Remove("Image");

            if (!ModelState.IsValid)
            {
                return View(product);
            }

            // Update product details
            existingProduct.PName = product.PName;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;
            existingProduct.Category = product.Category;
            existingProduct.Stock = product.Stock;
            existingProduct.IsActive = product.IsActive;

            // Update image only if new image is uploaded
            if (ImageFile != null && ImageFile.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    ImageFile.CopyTo(ms);
                    existingProduct.Image = ms.ToArray();
                }
            }

            _context.SaveChanges();

            return RedirectToAction("Products");
        }

        // 7. Delete Product
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteProduct(int id)
        {
            var product = _context.Products.Find(id);

            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            _context.SaveChanges();

            return RedirectToAction("Products");
        }
        [HttpGet]
        public IActionResult Orders()
        {
             var orders = _context.Orders
                         .OrderByDescending(o => o.OrderDate)
                         .ToList();

             return View(orders);
        }
        [HttpGet]
        public IActionResult Complaints()
        {
             var complaints = _context.Complaints
                .OrderByDescending(c => c.ComplaintDate)
                .ToList();

                return View(complaints);

        }


// Update complaint status
[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult UpdateComplaintStatus(int id, string status)
{
    var complaint = _context.Complaints.Find(id);

    if (complaint == null)
    {
        return NotFound();
    }

    if (status != "Pending" &&
        status != "In Progress" &&
        status != "Resolved")
    {
        return BadRequest();
    }

    complaint.Status = status;

    _context.SaveChanges();

    TempData["Success"] = "Complaint status updated successfully.";

    return RedirectToAction("Complaints");
}



    }
}
