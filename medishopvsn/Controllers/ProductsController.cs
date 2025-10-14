using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Project.Controllers
{
    public class ProductsController : Controller
    {
        private readonly CandidateContext _context;
        private IWebHostEnvironment _env;

        public ProductsController(CandidateContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Products
        public IActionResult Index()
        {
            var products = _context.Products
                .Include(p => p.Categories)
                .Include(p => p.ShopKeeper)
                .OrderByDescending(p => p.CreatedAt)
                .ToList();
            return View(products);
        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Categories)
                .Include(p => p.ShopKeeper)
                .FirstOrDefaultAsync(m => m.Id == id && m.IsActive && m.IsApproved && 
                    (m.ShopKeeper == null || m.ShopKeeper.Status == "Approved"));
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Products/Create
        public IActionResult Create()
        {
           
            ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }
 [HttpPost]
        [ValidateAntiForgeryToken]
        
        public async Task<IActionResult> Create(Product products, IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError("Image", "Product image is required");
                ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name");
                return View(products);
            }

            if (ModelState.IsValid)
            {
                string filestore = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(filestore))
                {
                    Directory.CreateDirectory(filestore);
                }
                
                string filename = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                string filepath = Path.Combine(filestore, filename);
                
                using (var stream = new FileStream(filepath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                
                products.Image = $"/uploads/{filename}";
                products.IsActive = true;
                products.IsApproved = true; // Auto-approve products created via admin
                products.CreatedAt = DateTime.Now;
                products.ShopKeeperId = null; // Admin-created products don't need shopkeeper

                _context.Add(products);
                await _context.SaveChangesAsync();
                
                TempData["SuccessMessage"] = "Product added successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name", products.CategoryId);
            return View(products);
        }

        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        // POST: Products/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product, IFormFile file)
        {
            var existingProduct = await _context.Products.FindAsync(id);
            if (existingProduct == null)
            {
                return NotFound();
            }

            // Update product properties
            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.CategoryId = product.CategoryId;

            // Handle file upload if provided
            if (file != null && file.Length > 0)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                existingProduct.Image = $"/uploads/{fileName}";
            }

            _context.Products.Update(existingProduct);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Categories)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }
    }
}
