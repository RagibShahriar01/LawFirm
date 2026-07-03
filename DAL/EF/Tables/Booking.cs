using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DAL.EF.Tables
{
    public  class Booking
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }
        public int LawyerId { get; set; }

        [Required]
        [MaxLength(20)]
        public string BkashPhone { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string TransactionNumber { get; set; } = null!;

        // 0 = Pending, 1 = Approved, 2 = Rejected
        public int PaymentStatus { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual Customer Customer { get; set; } = null!;
        public virtual Lawyer Lawyer { get; set; } = null!;
    }
}
