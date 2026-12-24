using Microsoft.AspNetCore.Mvc;

namespace ResidentEvil.Controllers
{
    public class QuizController : Controller
    {
        public IActionResult Index() => View();
    }
}
