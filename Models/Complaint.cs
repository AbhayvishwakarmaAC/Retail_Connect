
using System;
using System.ComponentModel.DataAnnotations;

namespace RetailConnect.Models
{
    public class Complaint
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string CustomerName { get; set; } = "";

        [Required]
        public string Subject { get; set; } = "";

        [Required]
        public string Description { get; set; } = "";

        public DateTime ComplaintDate { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Pending";
    }
}
