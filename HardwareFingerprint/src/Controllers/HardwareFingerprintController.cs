// HardwareFingerprintController.cs
using Microsoft.AspNetCore.Mvc;

namespace HardwareFingerprint.Controllers
{
    public class HardwareFingerprintController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}