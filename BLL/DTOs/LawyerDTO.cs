using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BLL.DTOs
{
    public class LawyerDTO
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")] 
        public string Name { get; set; } = null!;


        [Required(ErrorMessage = "Age is required")]
        [Range(18, 80, ErrorMessage = "Age must be between 18 and 80")]
        public int? Age { get; set; }

        

        [Required(ErrorMessage = "Phone is required")]
        [RegularExpression(@"^\d{11}$", ErrorMessage = "Phone must be exactly 11 digits")]
        public string Phone { get; set; }= null!;



        [Required(ErrorMessage = "Law institution is required")]
        public string LawPassedFrom { get; set; } = null!;

        [Required(ErrorMessage = "Cases Won is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Must be 0 or more")]
        public int? CaseWon { get; set; }


        [Required(ErrorMessage = "Cases Lost is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Must be 0 or more")]
        public int? CaseLost { get; set; }

        [Required(ErrorMessage = "Experience is required")]
        [Range(0, 60, ErrorMessage = "Must be between 0 and 60")]
        public int? Experience { get; set; }

        [Required(ErrorMessage = "Speciality is required")]
        public string Speciality { get; set; } = null!;

        [Required(ErrorMessage = "Charge per hour is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Must be greater than 0")]
        public decimal? ChargePerHour { get; set; }


        [Required(ErrorMessage = "Username is required")]
        public string Username { get; set; } = null!;

        public string? Password { get; set; }
        public string? ConfirmPassword { get; set; }

        public int Status { get; set; }

    }
}
