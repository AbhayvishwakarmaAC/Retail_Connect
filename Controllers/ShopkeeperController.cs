using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RetailConnect.Data;
using RetailConnect.Models;

namespace RetailConnect.Controllers
{
    public class ShopkeeperController : Controller
    {
        private readonly AppDbContext _context;

        public ShopkeeperController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Dashboard()
        {
            return View();
        }


        [HttpGet]
        public IActionResult AddProduct()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddProduct(Products product, IFormFile ImageFile)
        {
            if (ImageFile != null && ImageFile.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    ImageFile.CopyTo(ms);
                    product.Image = ms.ToArray();
                }

                // Remove the Required validation error for Image
                ModelState.Remove("Image");
            }
            else
            {
                ModelState.AddModelError("Image", "Please upload an image.");
            }

            if (ModelState.IsValid)
            {
                _context.Products.Add(product);
                _context.SaveChanges();

                return RedirectToAction("Dashboard");
            }

            return View(product);
        }
    }
}
