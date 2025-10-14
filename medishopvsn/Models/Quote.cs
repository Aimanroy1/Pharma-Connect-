using System;
using System.ComponentModel.DataAnnotations;

namespace Project.Models
{
    public class Quote
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Full name is required")]
        public string Full_Name { get; set; }

        [Required(ErrorMessage = "Company name is required")]
        public string Company_Name { get; set; }

        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; }

        [Required(ErrorMessage = "City is required")]
        public string City { get; set; }

        [Required(ErrorMessage = "State is required")]
        public string State { get; set; }

        [Required(ErrorMessage = "Postal code is required")]
        public string Postal_Code { get; set; }

        [Required(ErrorMessage = "Country is required")]
        public string Country { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Comments are required")]
        public string Comments { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
