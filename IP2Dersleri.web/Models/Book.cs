namespace IP2Dersleri.web.Models
{
    public class Book
    {
        //ismini
        //yazarını
        //yılını
        //baskı yılları
        public string title { get; set; }
        public string author { get; set; } 
        public string publisher { get; set; }
        public string[] pubyears { get; set; }
        public string ISBN { get; set; }
        public string language { get; set; }
        public string sayfasayi { get; set; }
        public string cevirmen { get; set; }



        public string imgurl { get; set; }
    }
    


}
