using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BLL.DTOs
{
    public class ForgotPasswordDTO
    {
        [Required(ErrorMessage = "Phone number is required")]
        public string Phone { get; set; } = null!;
    }
}
