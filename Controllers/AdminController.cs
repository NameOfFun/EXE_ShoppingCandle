using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UI_EXE.Data;
using UI_EXE.Models;

namespace UI_EXE.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDBContext _context;
        private readonly IWebHostEnvironment _env;

        public AdminController(AppDBContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Dashboard()
        {
            ViewBag.CategoryCount = await _context.Category.CountAsync();
            ViewBag.ProductCount = await _context.Products.CountAsync();
            ViewBag.UserCount = await _context.Users.CountAsync();
            return View();
        }

        public IActionResult ManagementAll() => View();

        // ================= CATEGORY CRUD =====================
        public async Task<IActionResult> ManageCategories()
        {
            var categories = await _context.Category.ToListAsync();
            return View(categories);
        }

        [HttpPost]
        public async Task<IActionResult> AddCategory(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
                return BadRequest("Tên danh mục không được để trống");

            _context.Category.Add(new Category { CategoryName = categoryName });
            await _context.SaveChangesAsync();
            return RedirectToAction("ManageCategories");
        }

        [HttpPost]
        public async Task<IActionResult> EditCategory(int id, string categoryName)
        {
            var cat = await _context.Category.FindAsync(id);
            if (cat == null) return NotFound();

            cat.CategoryName = categoryName;
            await _context.SaveChangesAsync();
            return RedirectToAction("ManageCategories");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var cat = await _context.Category.FindAsync(id);
            if (cat == null) return NotFound();

            _context.Category.Remove(cat);
            await _context.SaveChangesAsync();
            return RedirectToAction("ManageCategories");
        }

        // ================= PRODUCT CRUD =====================
        public async Task<IActionResult> ManageProducts()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .ToListAsync();
            ViewBag.Categories = await _context.Category.ToListAsync();
            return View(products);
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(Product product, IFormFile? imageFile)
        {
            if (imageFile != null)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
                var path = Path.Combine(_env.WebRootPath, "img", fileName);
                using var stream = new FileStream(path, FileMode.Create);
                await imageFile.CopyToAsync(stream);
                product.Image = "/img/" + fileName;
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return RedirectToAction("ManageProducts");
        }

        [HttpPost]
        public async Task<IActionResult> EditProduct(Product product)
        {
            var existing = await _context.Products.FindAsync(product.ProductID);
            if (existing == null) return NotFound();

            existing.Name = product.Name;
            existing.Price = product.Price;
            existing.StockQuantity = product.StockQuantity;
            existing.CategoryID = product.CategoryID;
            existing.Description = product.Description;
            await _context.SaveChangesAsync();

            return RedirectToAction("ManageProducts");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var p = await _context.Products.FindAsync(id);
            if (p == null) return NotFound();

            _context.Products.Remove(p);
            await _context.SaveChangesAsync();
            return RedirectToAction("ManageProducts");
        }

        // ================= USER MANAGEMENT =====================
        public async Task<IActionResult> ManageUsers()
        {
            var users = await _context.Users.ToListAsync();
            return View(users);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var u = await _context.Users.FindAsync(id);
            if (u == null) return NotFound();

            _context.Users.Remove(u);
            await _context.SaveChangesAsync();
            return RedirectToAction("ManageUsers");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Orders()
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateOrderStatus(int id, string status)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();

            order.Status = status;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Đã cập nhật trạng thái đơn #{id} thành '{status}'";
            return RedirectToAction("Orders");
        }

    }
}
