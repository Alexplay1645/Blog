using Microsoft.AspNetCore.Mvc;

namespace Classwork15_Blog.ViewComponents
{
    public class SubscriberViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View("Subscriber");
        }
    }

}
