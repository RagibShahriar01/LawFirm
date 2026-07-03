using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BLL.DTOs
{
    public class BookingDTO
    {


        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int LawyerId { get; set; }

        [Required(ErrorMessage = "Bkash phone is required")]
        public string BkashPhone { get; set; } = null!;

        [Required(ErrorMessage = "Transaction number is required")]
        public string TransactionNumber { get; set; } = null!;

        // 0=Pending, 1=Approved, 2=Rejected
        public int PaymentStatus { get; set; }

        public DateTime CreatedAt { get; set; }

        // Read-only display fields
        public string? CustomerName { get; set; }
        public string? CustomerPhone { get; set; }
        public string? CustomerAddress { get; set; }
        public string? LawyerName { get; set; }
        public string? LawyerPhone { get; set; }
        public string? LawyerSpeciality { get; set; }
        public decimal LawyerChargePerHour { get; set; }


    }
}
