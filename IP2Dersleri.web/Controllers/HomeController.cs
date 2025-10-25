using Microsoft.AspNetCore.Mvc;
using IP2Dersleri.web.Models;

namespace IP2Dersleri.web.Controllers
{
    public class HomeController : Controller
    {

        //public string Index()
        //{
        //    return "Şuan home kontroller index bölümündesin";
        //}
        public string About()
        {
            return "Şuan home kontroler about bölümü";
        }

        public string Contact()
        {
            return "şuan contact";
        }
        public IActionResult Index()
        {
            var Mybook = new Book();
            Mybook.title = "İnternet Programcılıgı 2";
            Mybook.author = "Muhammet ARSLAN";
            Mybook.publisher = "CMYO";
            Mybook.pubyears = new string[] { "2001", "1995", "2077" };


            return View( );
        }
    }
}
