using App.AuthFilters;
using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers
{
    public class AuthController : Controller
    {
        AdminService adminService;
        LawyerService lawyerService;
        CustomerService customerService;

        public AuthController(AdminService adminService, LawyerService lawyerService, CustomerService customerService)
        {
            this.adminService = adminService;
            this.lawyerService = lawyerService;
            this.customerService = customerService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginDTO());
        }

        [HttpPost]
        public IActionResult Login(LoginDTO dto)
        {
            if (!ModelState.IsValid) return View(dto);

            if (adminService.Login(dto.Username, dto.Password))
            {
                HttpContext.Session.SetString("Uname", dto.Username);
                HttpContext.Session.SetInt32("UType", 1);
                return RedirectToAction("Dashboard", "Admin");
            }

            var lawyer = lawyerService.Login(dto.Username, dto.Password);
            if (lawyer != null)
            {
                HttpContext.Session.SetString("Uname", dto.Username);
                HttpContext.Session.SetInt32("UType", 2);
                HttpContext.Session.SetInt32("Uid", lawyer.Id);
                return RedirectToAction("Dashboard", "Lawyer");
            }

            var customer = customerService.Login(dto.Username, dto.Password);
            if (customer != null)
            {
                HttpContext.Session.SetString("Uname", dto.Username);
                HttpContext.Session.SetInt32("UType", 3);
                HttpContext.Session.SetInt32("Uid", customer.Id);
                return RedirectToAction("Index", "Customer");
            }

            TempData["Msg"] = "Invalid username or password.";
            return View(dto);
        }

        [HttpGet]
        public IActionResult RegisterLawyer() => View(new LawyerDTO());

        [HttpPost]
        public IActionResult RegisterLawyer(LawyerDTO dto)
        {
            if (string.IsNullOrEmpty(dto.Password) || string.IsNullOrEmpty(dto.ConfirmPassword))
            {
                ModelState.AddModelError("Password", "Password is required.");
                return View(dto);
            }
            if (dto.Password != dto.ConfirmPassword)
            {
                ModelState.AddModelError("ConfirmPassword", "Passwords do not match.");
                return View(dto);
            }

            if (lawyerService.UsernameExists(dto.Username) || customerService.UsernameExists(dto.Username))
            {
                ModelState.AddModelError("Username", "Username already taken.");
                return View(dto);
            }

            if (lawyerService.PhoneExists(dto.Phone) || customerService.PhoneExists(dto.Phone))
            {
                ModelState.AddModelError("Phone", "Phone number already registered.");
                return View(dto);
            }

            if (ModelState.IsValid)
            {
                lawyerService.Register(dto);
                TempData["Msg"] = "Registration submitted. Please wait for admin approval.";
                return RedirectToAction("Login");
            }
            return View(dto);
        }

        // ✅ THIS WAS MISSING — fixes the HTTP 405 error
        [HttpGet]
        public IActionResult RegisterCustomer() => View(new CustomerDTO());

        [HttpPost]
        public IActionResult RegisterCustomer(CustomerDTO dto)
        {
            if (string.IsNullOrEmpty(dto.Password) || string.IsNullOrEmpty(dto.ConfirmPassword))
            {
                ModelState.AddModelError("Password", "Password is required.");
                return View(dto);
            }
            if (dto.Password != dto.ConfirmPassword)
            {
                ModelState.AddModelError("ConfirmPassword", "Passwords do not match.");
                return View(dto);
            }

            if (customerService.UsernameExists(dto.Username) || lawyerService.UsernameExists(dto.Username))
            {
                ModelState.AddModelError("Username", "Username already taken.");
                return View(dto);
            }

            if (customerService.PhoneExists(dto.Phone) || lawyerService.PhoneExists(dto.Phone))
            {
                ModelState.AddModelError("Phone", "Phone number already registered.");
                return View(dto);
            }

            if (ModelState.IsValid)
            {
                customerService.Register(dto);
                TempData["Msg"] = "Registration successful. You can now login.";
                return RedirectToAction("Login");
            }
            return View(dto);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View(new ForgotPasswordDTO());
        }

        [HttpPost]
        public IActionResult ForgotPassword(ForgotPasswordDTO dto)
        {
            if (!ModelState.IsValid) return View(dto);

            var lawyer = lawyerService.GetByPhone(dto.Phone);
            if (lawyer != null)
            {
                return RedirectToAction("ResetPassword", new
                {
                    userId = lawyer.Id,
                    userType = "lawyer"
                });
            }

            var customer = customerService.GetByPhone(dto.Phone);
            if (customer != null)
            {
                return RedirectToAction("ResetPassword", new
                {
                    userId = customer.Id,
                    userType = "customer"
                });
            }

            TempData["Msg"] = "No account found with this phone number.";
            return View(dto);
        }

        [HttpGet]
        public IActionResult ResetPassword(int userId, string userType)
        {
            return View(new ResetPasswordDTO
            {
                UserId = userId,
                UserType = userType
            });
        }

        [HttpPost]
        public IActionResult ResetPassword(ResetPasswordDTO dto)
        {
            if (!ModelState.IsValid) return View(dto);

            if (dto.NewPassword != dto.ConfirmPassword)
            {
                ModelState.AddModelError("ConfirmPassword", "Passwords do not match.");
                return View(dto);
            }

            if (dto.UserType == "lawyer")
            {
                lawyerService.UpdatePassword(dto.UserId, dto.NewPassword);
            }
            else if (dto.UserType == "customer")
            {
                customerService.UpdatePassword(dto.UserId, dto.NewPassword);
            }

            TempData["Msg"] = "Password changed successfully. Please login.";
            return RedirectToAction("Login");
        }
    }
}