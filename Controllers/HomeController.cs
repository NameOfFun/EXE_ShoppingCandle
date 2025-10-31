using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using UI_EXE.Data;
using UI_EXE.Models;

namespace YourProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDBContext _context;

        private readonly UserManager<Users> _userManager;
        public HomeController(AppDBContext context, UserManager<Users> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult HomePage()
        {
            return View();
        }

        public IActionResult Index() => RedirectToAction(nameof(HomePage));
        
        public async Task<IActionResult> Product()
        {
            var categories = await _context.Category
                .Include(c => c.Products)
                .ToListAsync();

            return View(categories);
        }
        public async Task<IActionResult> ProductDetail(string slug)
        {
            if (string.IsNullOrEmpty(slug))
                return NotFound();

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Slug == slug);

            if (product == null)
                return NotFound();

            return View(product); 
        }

        [Authorize] // ✅ Yêu cầu phải login mới add
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // ✅ Tìm cart của user
            var cart = await _context.Cart
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                _context.Cart.Add(cart);
                await _context.SaveChangesAsync();
            }

            // ✅ Tìm sản phẩm trong giỏ có chưa
            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.CartID == cart.CartID && ci.ProductID == productId);

            if (cartItem != null)
            {
                // → Nếu đã có thì cộng số lượng
                cartItem.Quantity += quantity;
            }
            else
            {
                // → Chưa có thì tạo mới
                cartItem = new CartItem
                {
                    CartID = cart.CartID,
                    ProductID = productId,
                    Quantity = quantity
                };
                _context.CartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Cart");
        }

        // 🔥 CART
        [Authorize]
        public async Task<IActionResult> Cart()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var cart = await _context.Cart
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.CartItems.Any())
            {
                ViewBag.Message = "Giỏ hàng trống 😢";
                return View(new List<CartItem>());
            }

            return View(cart.CartItems.ToList());
        }


        // ❌ Remove Item khỏi giỏ
        [Authorize]
        public async Task<IActionResult> RemoveItem(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var item = await _context.CartItems
                .Include(ci => ci.Cart)
                .FirstOrDefaultAsync(ci => ci.CartItemID == id &&
                                           ci.Cart.UserId == userId);

            if (item != null)
            {
                _context.CartItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Cart");
        }

        // 🔺 Update quantity
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int id, int quantity)
        {
            var item = await _context.CartItems.FindAsync(id);

            if (item != null && quantity > 0)
            {
                item.Quantity = quantity;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Cart");
        }
        public IActionResult IncreaseQuantity(int id)
        {
            var item = _context.CartItems.FirstOrDefault(x => x.CartItemID == id);
            if (item != null)
            {
                item.Quantity++;
                _context.SaveChanges();
            }

            return RedirectToAction("Cart");
        }

        public IActionResult DecreaseQuantity(int id)
        {
            var item = _context.CartItems.FirstOrDefault(x => x.CartItemID == id);
            if (item != null)
            {
                if (item.Quantity > 1)
                {
                    item.Quantity--;
                }
                else
                {
                    _context.CartItems.Remove(item);
                }
                _context.SaveChanges();
            }

            return RedirectToAction("Cart");
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Checkout()
        {
            // ✅ Lấy user hiện tại
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            // ⚠️ Kiểm tra thông tin cá nhân
            if (string.IsNullOrEmpty(user.PhoneNumber) || string.IsNullOrEmpty(user.Address))
            {
                TempData["Warning"] = "Vui lòng cập nhật thông tin cá nhân trước khi đặt hàng.";
                return RedirectToAction("ProfileEdit", "Account");
            }

            // 🛒 Lấy tất cả CartItem thuộc về Cart của user này
            var cartItems = await _context.CartItems
                .Include(ci => ci.Product)
                .Include(ci => ci.Cart)
                .Where(ci => ci.Cart.UserId == user.Id)
                .ToListAsync();

            if (!cartItems.Any())
            {
                TempData["Error"] = "Giỏ hàng của bạn đang trống.";
                return RedirectToAction("Cart");
            }

            // 💰 Tính tổng tiền + phí ship
            decimal totalAmount = cartItems.Sum(x => x.Product.Price * x.Quantity) + 20000;

            // 📦 Tạo đơn hàng mới
            var order = new Order
            {
                UserId = user.Id,
                TotalAmount = totalAmount,
                OrderDate = DateTime.Now,
                Address = user.Address,
                Status = "Pending"
            };
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // ➕ Thêm chi tiết đơn hàng
            foreach (var item in cartItems)
            {
                _context.OrderDetails.Add(new OrderDetail
                {
                    OrderID = order.OrderID,
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    Price = item.Product.Price
                });
            }

            // ❌ Xóa hết cart sau khi đặt hàng
            _context.CartItems.RemoveRange(cartItems);
            await _context.SaveChangesAsync();

            TempData["Success"] = "🎉 Đặt hàng thành công!";
            return RedirectToAction("OrderSuccess");
        }
        public IActionResult OrderSuccess()
        {
            return View();
        }
        public IActionResult About() => View();
        public IActionResult Contact() => View();
        
    }

}

