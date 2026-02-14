using Microsoft.AspNetCore.Mvc;
// this handles requests for the home and about pages
namespace Mission6Assignment.Controllers
{
    public class HomeController : Controller
    {
        //returns homepage
        public IActionResult Index() => View();
        //returns about page
        public IActionResult About() => View();
    }
}