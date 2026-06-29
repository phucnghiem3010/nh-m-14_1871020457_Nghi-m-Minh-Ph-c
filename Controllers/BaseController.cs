using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GymManagement.Controllers
{
    /// <summary>
    /// Base controller that provides session-based auth helpers.
    /// </summary>
    public abstract class BaseController : Controller
    {
        protected int? CurrentUserId => HttpContext.Session.GetInt32("UserId");
        protected string? CurrentVaiTro => HttpContext.Session.GetString("VaiTro");
        protected bool IsLoggedIn => CurrentUserId.HasValue;
        protected bool IsAdmin => CurrentVaiTro == "Admin";
        protected bool IsMember => CurrentVaiTro == "Member";

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
            ViewBag.CurrentUserId = CurrentUserId;
            ViewBag.CurrentVaiTro = CurrentVaiTro;
            ViewBag.HoTen = HttpContext.Session.GetString("HoTen");
            ViewBag.AnhDaiDien = HttpContext.Session.GetString("AnhDaiDien");
        }

        protected IActionResult RequireLogin()
        {
            if (!IsLoggedIn)
                return RedirectToAction("Login", "Auth", new { returnUrl = Request.Path });
            return null!;
        }

        protected IActionResult RequireAdmin()
        {
            var check = RequireLogin();
            if (check != null) return check;
            if (!IsAdmin)
                return RedirectToAction("AccessDenied", "Auth");
            return null!;
        }
    }
}
