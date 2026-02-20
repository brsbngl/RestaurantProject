using Microsoft.AspNetCore.Mvc;

namespace RestaurantProject.ViewComponents.AdminLayoutComponents
{
    public class _AdminLayoutSidebarViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View(); 
        }
    }
}
