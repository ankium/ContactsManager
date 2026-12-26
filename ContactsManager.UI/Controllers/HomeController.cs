using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Authorization;

namespace CRUDExample.Controllers
{
    public class HomeController : Controller
    {
        [Route("Error")]
        [AllowAnonymous]
        public IActionResult Error()
        {
            ViewBag.ErrorMessage = HttpContext.Features.Get<IExceptionHandlerFeature>()?.Error?.Message.ToString();
            return View("Error");//Views/Home/Error.cshtml
        }
    }
}
