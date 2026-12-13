using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using TechVault.DTOs;

namespace TechVault.ViewComponents
{
    public class CartSummaryViewComponent : ViewComponent
    {
        public const string CartSessionKey = "TechVault_Cart";

        public IViewComponentResult Invoke()
        {
            int itemCount = 0;
            var cartJson = HttpContext.Session.GetString(CartSessionKey);

            if (!string.IsNullOrWhiteSpace(cartJson))
            {
                try
                {
                    var items = JsonSerializer.Deserialize<List<SessionCartLine>>(cartJson);
                    itemCount = items?.Sum(i => i.Quantity) ?? 0;
                }
                catch
                {
                    itemCount = 0;
                }
            }

            return View(itemCount);
        }
    }
}