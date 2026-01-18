using Hotel_registration_system.Web.Models;
using Hotel_registration_system.Web.Models.Data;
using Microsoft.AspNetCore.Mvc;

namespace Hotel_registration_system.Web.Controllers
{
    public class HotelController : Controller
    {
        private readonly HotelDbcontext _db;
        public HotelController(HotelDbcontext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            List<HotelRegistration> hotelobj = _db.HotelRegistrations.ToList();
            return View(hotelobj);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(HotelRegistration obj)
        {
            _db.HotelRegistrations.Add(obj);
            _db.SaveChanges();
            return RedirectToAction("Index");

        }
        public IActionResult Edit(int id)
        {
            var User = _db.HotelRegistrations.Find(id);
            return View(User);
        }

        [HttpPost]
        public IActionResult Edit(HotelRegistration obj)
        {
            _db.HotelRegistrations.Update(obj);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            var User = _db.HotelRegistrations.Find(id);
            return View(User);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult Delete(HotelRegistration obj)
        {
            _db.HotelRegistrations.Remove(obj);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
