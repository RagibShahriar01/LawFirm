using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers
{
    public class LawyerController : Controller
    {
        LawyerService lawyerService;
        BookingService bookingService;

        public LawyerController(LawyerService lawyerService, BookingService bookingService)
        {
            this.lawyerService = lawyerService;
            this.bookingService = bookingService;
        }

        public IActionResult Dashboard() => View();


        [HttpGet]
        public IActionResult Profile()
        {
            int id = HttpContext.Session.GetInt32("Uid")!.Value;
            var data = lawyerService.Get(id);
            return View(data);
        }

        [HttpPost]
        public IActionResult Profile(LawyerDTO dto)
        {
            dto.Id = HttpContext.Session.GetInt32("Uid")!.Value;
            lawyerService.Update(dto);
            TempData["Msg"] = "Profile updated successfully.";
            return RedirectToAction("Profile");
        }

        public IActionResult CustomerList()
        {
            int id = HttpContext.Session.GetInt32("Uid")!.Value;
            var data = bookingService.GetByLawyer(id);
            return View(data);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}