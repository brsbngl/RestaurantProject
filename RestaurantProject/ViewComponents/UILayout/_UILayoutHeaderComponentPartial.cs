using Microsoft.AspNetCore.Mvc;

namespace RestaurantProject.ViewComponents.UILayout
{
    public class _UILayoutHeaderComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
