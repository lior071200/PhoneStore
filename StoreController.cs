using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PhoneStore.Models; // ייבוא המודל של הפלאפון שיצרת

namespace PhoneStore
{ 
    public class StoreController : Controller
    {
        private List<Phone> _phones = new List<Phone>
        {
            new Phone { Id = 1, Name = "iPhone 14", Price = 3500, Description = "The latest iPhone" },
            new Phone { Id = 2, Name = "Samsung Galaxy S22", Price = 3200, Description = "Powerful Android phone" },
            new Phone { Id = 3, Name = "Google Pixel 7", Price = 2800, Description = "Great camera and pure Android experience" },
            new Phone { Id = 4, Name = "Wireless Headphones", Price = 800, Description = "Noise-cancelling headphones", ImageUrl = "/Images/headphones.jpg" },
            new Phone { Id = 5, Name = "Fast Charger", Price = 150, Description = "25W fast charger", ImageUrl = "/Images/charger.jpg" },
            new Phone { Id = 6, Name = "Xiaomi 12", Price = 2000, Description = "High-performance phone at a great price", ImageUrl = "/Images/xiaomi12.jpg" },
            new Phone { Id = 7, Name = "iPhone SE", Price = 1800, Description = "Compact and powerful iPhone", ImageUrl = "/Images/iphonese.jpg" },
            new Phone { Id = 8, Name = "Samsung Galaxy A53", Price = 1700, Description = "Great mid-range Samsung phone", ImageUrl = "/Images/galaxya53.jpg" }};
        // GET: Store
        public ActionResult Index()
        {
            var phones = new List<PhoneStore.Models.Phone>();
            return View(_phones);
        }
    };

}    