using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DAL.EF.Tables
{
    public class Lawyer
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        public int Age { get; set; }

        [Required]
        [MaxLength(20)]
        public string Phone { get; set; } = null!;

        [Required]
        [MaxLength(200)]
        public string LawPassedFrom { get; set; } = null!;

        public int CaseWon { get; set; }
        public int CaseLost { get; set; }
        public int Experience { get; set; }

        [Required]
        [MaxLength(100)]
        public string Speciality { get; set; } = null!;

        public decimal ChargePerHour { get; set; }

        [Required]
        [MaxLength(50)]
        public string Username { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string Password { get; set; } = null!;

        // 0 = Pending, 1 = Approved, 2 = Rejected
        public int Status { get; set; } = 0;

        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
