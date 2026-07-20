using System.ComponentModel.DataAnnotations;

namespace LactoSurControl_web.Models
{
    public class LsControl
    {
        public class Users
        {
            [Key]
            public int UId { get; set; }

            [Required]
            [MaxLength(100)]
            public string Name { get; set; }

            [Required]
            [MaxLength(150)]
            public string Email { get; set; }

            [Required]
            public string Password { get; set; }

            public bool Status { get; set; }
        }

        public class Otp
        {
            [Key]
            public int Id { get; set; }

            [Required]
            [MaxLength(150)]
            public string Email { get; set; }

            [Required]
            [MaxLength(255)]
            public string OTP { get; set; }
            public DateTime CreatedAt { get; set; }
            public DateTime Expiry { get; set; }
            public int ResendCount { get; set; }
        }
        public class DealerchangeHistory
        {
            [Key]
            public int Id { get; set; }

            public int UserId { get; set; }

            [Required]
            [MaxLength(100)]
            public string Name { get; set; } 

            public DateTime Date { get; set; }

            [MaxLength(100)]
            public string Dealer1 { get; set; } 

            [MaxLength(100)]
            public string Dealer2 { get; set; } 

            [MaxLength(100)]
            public string Dealer3 { get; set; }
        }
        //********************************************

        public class DealerChangeHistoryDto
        {
            public int UserId { get; set; }

            public string Dealer1 { get; set; }

            public string Dealer2 { get; set; }

            public string Dealer3 { get; set; } 
        }
    }
}
