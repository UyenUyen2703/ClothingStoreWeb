using ClothingStoreProject.AppData;
using ClothingStoreProject.Models;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;

namespace ClothingStoreProject.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDBContext _context;
        public const string CART_KEY = "Cart"; //dat ten key de luu vao session

        public CartController(AppDBContext context)
        {
            _context = context;
        }

        [Route("/cart", Name = "cart")]
        public IActionResult Index()
        {
            var cart = GetCartItems();
            return View(cart);
        }

        [HttpPost]
        public IActionResult AddToCart(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            var cart = GetCartItems();
            var item = cart.FirstOrDefault(p => p.ProductId == id);
            if (item != null)
            {
                item.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    Quantity = 1,
                    UnitPrice = product.Price ?? 0,
                    Discount = product.Discount ?? 0,
                    Image = product.Images
                });
            }

            SaveCartSession(cart);
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult Update(int productId, int quantity)
        {
            var cart = GetCartItems();
            var item = cart.FirstOrDefault(p => p.ProductId == productId);
            if (item != null && quantity > 0)
            {
                item.Quantity = quantity;
            }
            SaveCartSession(cart);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Remove(int productId)
        {
            var cart = GetCartItems();
            var item = cart.FirstOrDefault(p => p.ProductId == productId);
            if (item != null)
            {
                cart.Remove(item);
            }
            SaveCartSession(cart);
            return RedirectToAction(nameof(Index));
        }

        // Helpers
        private List<CartItem> GetCartItems()
        {
            //lấy dữ liệu chuổi session từ Key - là biến hằng số khai báo ở trên "Cart"
            var session = HttpContext.Session.GetString(CART_KEY);
            //xem giỏ hàng có tồn tại trong session không
            if (session != null)
            {
                //chuyển các dữ liệu dạng JSON thành list
                return JsonSerializer.Deserialize<List<CartItem>>(session);
            }
            return new List<CartItem>();
        }
        //lưu session lại - lưu sp có trong giỏ hàng của user đó lại 
        private void SaveCartSession(List<CartItem> cart)
        {
            //chuyển list thành JSON nhờ vào Serialize()
            HttpContext.Session.SetString(CART_KEY, JsonSerializer.Serialize(cart));
        }

        // Xóa cart khỏi session
        private void ClearCart()
        {
            var session = HttpContext.Session;
            session.Remove(CART_KEY);
        }

        [Authorize]
        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = GetCartItems();

            if (cart == null || cart.Count == 0)
            {
                TempData["Message"] = "Your cart is empty!";
                return RedirectToAction("Index");
            }

            return View(cart);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> PlaceOrder(string address)
        {
            var cart = GetCartItems();
            if (cart == null || cart.Count == 0)
            {
                TempData["Error"] = "Your cart is empty!";
                return RedirectToAction("Index");
            }

            // Lấy user hiện tại
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            // Tính tổng tiền
            double total = cart.Sum(i => i.Total ?? 0);

            // Tạo order mới
            var order = new Order
            {
                UserId = userId,
                Address = address ?? "Address not updated",
                Price = total,
                CreatedAt = DateTime.Now,
                Status = "Ordered"
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Thêm từng sản phẩm trong cart vào OrderProduct
            foreach (var item in cart)
            {
                var orderProduct = new OrderProduct
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity
                };
                _context.OrderProducts.Add(orderProduct);
            }

            await _context.SaveChangesAsync();

            // Xoá giỏ hàng
            ClearCart();

            TempData["Success"] = "Order successful!";
            TempData["OrderId"] = order.Id;
            return RedirectToAction("Index", "Home");
        }

    }
}