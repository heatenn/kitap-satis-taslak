using IP2Dersleri.web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace IP2Dersleri.web.Controllers
{
    public class KitapController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult List()
        {
            var kitaplistesi = new List<Book> {
            new Book{author="Oliver Bovden",title="Assassin's Creed Rönesans - Suikastçının İnancı",publisher="Heatenn Yayınevi",ISBN="9789944828376",language="Türkçe",cevirmen="Ufuk Yılmaz",sayfasayi="479", pubyears=new string[]{"2014"},imgurl="/img/1.jpg" },
            new Book{author="Oliver Bovden",title="Assassin's Creed Kara Sancak - Suikastçının İnancı ",publisher="Heatenn Yayınevi",ISBN="9786051735702",language="Türkçe",cevirmen="Ömer Ezer",sayfasayi="392",pubyears=new string[]{"2019"},imgurl="/img/2_new.jpg" },
            new Book{author="Oliver Bovden",title="Assassin's Creed Yoldaşlık - Suikastçının İnancı",publisher="Heatenn Yayınevi",ISBN="9789944829052",language="Türkçe",cevirmen="Ufuk Yılmaz",sayfasayi="503", pubyears=new string[]{"2014"},imgurl="/img/3.jpg" },

            
            };

            return View("Book",kitaplistesi);
            
        }



        //public string Kitaplistesi()
        //{
        //    return "Kitap listen burda olacak yakın zamanda";
        //}
    }

}
