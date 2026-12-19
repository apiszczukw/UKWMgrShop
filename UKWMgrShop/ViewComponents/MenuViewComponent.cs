

using Microsoft.AspNetCore.Mvc;
using UKWMgrShop.DAL;
using UKWMgrShop.Infrastructure;

namespace UKWMgrShop.ViewComponents
{
    public class MenuViewComponent : ViewComponent
    {
        FilmsContext db;
        CartManager cartManager;

        public MenuViewComponent(FilmsContext db)
        {
            this.db = db;
            cartManager = new();
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = db.Categories.ToList();
            ViewBag.CartQuantity = cartManager.GetCartQuantity(HttpContext.Session);

            return await Task.FromResult(View("_Menu", categories));
        }
    }
}
