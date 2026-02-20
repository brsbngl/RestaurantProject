using Microsoft.AspNetCore.Mvc;

namespace RestaurantProject.ViewComponents.UILayout
{
    public class _UILayoutScriptComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
