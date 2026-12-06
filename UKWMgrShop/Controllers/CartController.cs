using Microsoft.AspNetCore.Mvc;
using UKWMgrShop.DAL;
using UKWMgrShop.Infrastructure;
using UKWMgrShop.Models;

namespace UKWMgrShop.Controllers
{
    public class CartController : Controller
    {
        FilmsContext db;
        CartManager cartManager;

        public CartController(FilmsContext db)
        {
            this.db = db;
            cartManager = new();
        }

        public IActionResult Index()
        {
            var cart = cartManager.GetItems(HttpContext.Session);

            ViewBag.total = cartManager.GetCartValue(HttpContext.Session);


            return View(cart);
        }

        public IActionResult AddToCart(int id)
        {
            cartManager.AddToCart(HttpContext.Session, id, db);

            return RedirectToAction("Index");
        }

        public IActionResult RemoveFromCart(int id)
        {
            var model = new RemoveItemViewModel()
            {
                itemId = id,
                itemQuantity = cartManager.RemoveFromCart(HttpContext.Session, id),
                cartValue = cartManager.GetCartValue(HttpContext.Session)
            };


            return Json(model);
        }
    }
}
