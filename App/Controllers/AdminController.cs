using App.AuthFilters;
using BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers
{
    [AdminAccess]
    public class AdminController : Controller
    {
        LawyerService lawyerService;
        CustomerService customerService;
        BookingService bookingService;

        public AdminController(LawyerService lawyerService, CustomerService customerService, BookingService bookingService)
        {
            this.lawyerService = lawyerService;
            this.customerService = customerService;
            this.bookingService = bookingService;
        }

        public IActionResult Dashboard() => View();

        public IActionResult LawyerRequests()
        {
            var data = lawyerService.GetPending();
            return View(data);
        }

        public IActionResult ApproveLawyer(int id)
        {
            lawyerService.Approve(id);
            return RedirectToAction("LawyerRequests");
        }

        public IActionResult RejectLawyer(int id)
        {
            lawyerService.Reject(id);
            return RedirectToAction("LawyerRequests");
        }

        public IActionResult CustomerList()
        {
            var data = customerService.Get();
            return View(data);
        }

        public IActionResult DeleteCustomer(int id)
        {
            customerService.Delete(id);
            return RedirectToAction("CustomerList");
        }

        public IActionResult ApprovedLawyers()
        {
            var data = lawyerService.GetApproved();
            return View(data);
        }

        public IActionResult DeleteLawyer(int id)
        {
            lawyerService.Delete(id);
            return RedirectToAction("ApprovedLawyers");
        }

        public IActionResult PaymentVerification()
        {
            var data = bookingService.GetPending();
            return View(data);
        }

        public IActionResult ApprovePayment(int id)
        {
            bookingService.Approve(id);
            return RedirectToAction("PaymentVerification");
        }

        public IActionResult RejectPayment(int id)
        {
            bookingService.Reject(id);
            return RedirectToAction("PaymentVerification");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }
    }
}