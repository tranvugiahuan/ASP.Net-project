using FinalProject.AppData;
using FinalProject.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Claims;

namespace FinalProject.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDBContext _context;
        public const string CARTKEY = "cart";

        public ProductController(AppDBContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var viewModel = new ProductHomeViewModel
            {
                
                NewProducts = _context.Products
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(5)
                    .ToList(),

                
                AllProducts = _context.Products.ToList()
            };

            return View(viewModel);
        }

        public IActionResult Detail(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        public IActionResult ListPro(int id)
        {
            var viewModel = new ProductHomeViewModel
            {
                
                NewProducts = _context.Products
                    .Where(p => p.CategoryId == id)
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(5)
                    .ToList(),

               
                AllProducts = _context.Products
                    .Where(p => p.CategoryId == id)
                    .ToList()
            };

            return View(viewModel);
        }

        List<OrderProduct> GetCartItems()
        {
            var session = HttpContext.Session;
            string jsoncart = session.GetString(CARTKEY);
            if (jsoncart != null)
            {
                return JsonConvert.DeserializeObject<List<OrderProduct>>(jsoncart);
            }
            return new List<OrderProduct>();
        }

        void SaveCartSession(List<OrderProduct> ls)
        {
            var session = HttpContext.Session;
            string jsoncart = JsonConvert.SerializeObject(ls);
            session.SetString(CARTKEY, jsoncart);
        }

        [Route("addcart/{productid:int}", Name = "addcart")]
        public IActionResult AddToCart([FromRoute] int productid)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == productid);
            if (product == null) return NotFound("Không có sản phẩm");

            var cart = GetCartItems();
            var cartitem = cart.Find(p => p.ProductId == productid);

            if (cartitem != null)
            {
                cartitem.Quantity = (cartitem.Quantity ?? 0) + 1;
            }
            else
            {
                cart.Add(new OrderProduct()
                {
                    ProductId = product.Id,
                    Quantity = 1,
                    Price = (double?)product.Price,
                    Product = product
                });
            }

            SaveCartSession(cart);

            string url = Request.Headers["Referer"].ToString();
            if (string.IsNullOrEmpty(url)) return RedirectToAction("Index");
            return Redirect(url);
        }

        [Route("/cart", Name = "cart")]
        public IActionResult Cart()
        {
            return View(GetCartItems());
        }

        [Route("/updatecart", Name = "updatecart")]
        [HttpPost]
        public IActionResult UpdateCart([FromForm] int productid, [FromForm] int quantity)
        {
            var cart = GetCartItems();
            var cartitem = cart.Find(p => p.ProductId == productid);
            if (cartitem != null)
            {
                cartitem.Quantity = quantity;
            }
            SaveCartSession(cart);
            return Ok();
        }

        [Route("/removecart/{productid:int}", Name = "removecart")]
        public IActionResult RemoveCart([FromRoute] int productid)
        {
            var cart = GetCartItems();
            var cartitem = cart.Find(p => p.ProductId == productid);
            if (cartitem != null)
            {
                cart.Remove(cartitem);
            }
            SaveCartSession(cart);
            return RedirectToAction(nameof(Cart));
        }




        [Route("/checkout")]
        public IActionResult Checkout()
        {
            var cart = GetCartItems();
            if (cart.Count == 0)
                return RedirectToAction("Cart");

            if (!User.Identity.IsAuthenticated)
                return Redirect("/Identity/Account/Login");

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = _context.Users.FirstOrDefault(u => u.Id == userId);

            var vm = new CheckoutViewModel
            {
                FullName = user.FullName,
                Address = user.Address,
                PhoneNumber = user.PhoneNumber,
                CartItems = cart,
                TotalPrice = cart.Sum(x => (x.Price ?? 0) * (x.Quantity ?? 0))
            };

            return View(vm);
        }



        [HttpPost]
        [Route("/placeorder")]
        public IActionResult PlaceOrder(FinalProject.Models.CheckoutViewModel model)
        {
            var cart = GetCartItems();
            if (cart == null || cart.Count == 0)
            {
                return RedirectToAction("Cart");
            }


            var order = new Order
            {
                UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                CreatedAt = DateTime.Now,
                Status = "Pending"

            };

            _context.Orders.Add(order);
            _context.SaveChanges();


            foreach (var item in cart)
            {
                var orderDetail = new OrderProduct
                {

                    OrderId = (int)order.Id,


                    ProductId = item.ProductId,


                    Quantity = item.Quantity ?? 0,
                    Price = item.Price ?? 0
                };

                _context.OrderProducts.Add(orderDetail);
            }

            _context.SaveChanges();

            HttpContext.Session.Remove(CARTKEY);

            return RedirectToAction("OrderSuccess");
        }
        [Route("/order-success")]
        public IActionResult OrderSuccess()
        {
            return View();
        }
        public IActionResult Search(string keyword)
        {
            var products = _context.Products
                .Where(p => p.Name.Contains(keyword))
                .ToList();

            return View(products);
        }

        public IActionResult New()
        {

            var limitDate = DateTime.Now.AddDays(-14);


            var products = _context.Products
                .Where(p => p.CreatedAt >= limitDate)
                .OrderByDescending(p => p.CreatedAt) 
                .ToList();

            return View(products);
        }
    }
}