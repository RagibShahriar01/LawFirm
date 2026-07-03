using App.AuthFilters;
using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers
{
    [CustomerAccess]
    public class CustomerController : Controller
    {
        CustomerService customerService;
        LawyerService lawyerService;
        BookingService bookingService;

        public CustomerController(CustomerService customerService, LawyerService lawyerService, BookingService bookingService)
        {
            this.customerService = customerService;
            this.lawyerService = lawyerService;
            this.bookingService = bookingService;
        }

        public IActionResult Index(string? search, decimal minPrice = 0, decimal maxPrice = 999999)
        {
            var data = lawyerService.GetApproved();

            if (!string.IsNullOrEmpty(search))
                data = data.Where(l =>
                    l.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    l.Speciality.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();

            data = data.Where(l => l.ChargePerHour >= minPrice && l.ChargePerHour <= maxPrice).ToList();

            ViewBag.Search = search ?? "";
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice == 999999 ? "" : maxPrice.ToString();
            return View(data);
        }

        public IActionResult LawyerDetail(int id)
        {
            var data = lawyerService.Get(id);
            int customerId = HttpContext.Session.GetInt32("Uid")!.Value;
            ViewBag.AlreadyBooked = bookingService.AlreadyBooked(customerId, id);
            return View(data);
        }

        [HttpGet]
        public IActionResult Payment(int Id)
        {
            var lawyer = lawyerService.Get(Id);
            if (lawyer == null) return RedirectToAction("Index");

            ViewBag.Lawyer = lawyer;
            return View(new BookingDTO
            {
                LawyerId = Id,
                CustomerId = HttpContext.Session.GetInt32("Uid")!.Value
            });
        }

        [HttpPost]
        public IActionResult Payment(BookingDTO dto)
        {
            int customerId = HttpContext.Session.GetInt32("Uid") ?? 0;

            if (customerId == 0)
                return Content("Session expired. Please login again.");

            dto.CustomerId = customerId;

            if (string.IsNullOrEmpty(dto.BkashPhone) || string.IsNullOrEmpty(dto.TransactionNumber))
            {
                ViewBag.Lawyer = lawyerService.Get(dto.LawyerId);
                ViewBag.Error = "Please fill all fields.";
                return View(dto);
            }

            try
            {
                bookingService.Create(dto);
                TempData["Msg"] = "Payment submitted. Awaiting admin verification.";
                return RedirectToAction("BookedList");
            }
            catch (Exception ex)
            {
                ViewBag.Lawyer = lawyerService.Get(dto.LawyerId);
                ViewBag.Error = "Something went wrong: " + ex.Message;
                return View(dto);
            }
        }

        [HttpGet]
        public IActionResult Dashboard()
        {
            int id = HttpContext.Session.GetInt32("Uid")!.Value;
            var data = customerService.Get(id);
            return View(data);
        }

        [HttpPost]
        public IActionResult Dashboard(CustomerDTO dto)
        {
            dto.Id = HttpContext.Session.GetInt32("Uid")!.Value;
            customerService.Update(dto);
            TempData["Msg"] = "Profile updated successfully.";
            return RedirectToAction("Dashboard");
        }

        public IActionResult BookedList()
        {
            int id = HttpContext.Session.GetInt32("Uid")!.Value;
            var data = bookingService.GetByCustomer(id);
            return View(data);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}