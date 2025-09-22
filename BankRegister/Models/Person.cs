
using System.ComponentModel.DataAnnotations;

namespace BankRegister.Models
{
    public class Person
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [RegularExpression("^[a-zA-Z ]+$", ErrorMessage = "Name can only contain letters and spaces")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Mobile number is required")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Enter a valid 10-digit mobile number")]
        public string Mobile { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "Role is required")]
        public string Role { get; set; } // (this is for User, Staff, Admin)

        public bool IsDeleted { get; set; } = false;
    }
}



























//using System.ComponentModel.DataAnnotations;

//namespace BankRegister.Models
//{
//    public class Person
//    {
//        public int Id { get; set; }

//        [Required(ErrorMessage = "Name is required")]
//        [RegularExpression("^[a-zA-Z ]+$", ErrorMessage = "Name can only contain letters and spaces")]
//        public string Name { get; set; }

//        [Required(ErrorMessage = "Mobile number is required")]
//        [RegularExpression(@"^\d{10}$", ErrorMessage = "Enter a valid 10-digit mobile number")]
//        public string Mobile { get; set; }

//        [Required(ErrorMessage = "Email is required")]
//        [EmailAddress(ErrorMessage = "Enter a valid email address")]
//        public string Email { get; set; }

//        [Required(ErrorMessage = "Gender is required")]
//        public string Gender { get; set; }

//        [Required(ErrorMessage = "Password is required")]
//        [DataType(DataType.Password)]
//        public string Password { get; set; }

//        [Required(ErrorMessage = "Role is required")]
//        public string Role { get; set; }

//        public bool IsDeleted { get; set; } = false;
//    }
//}






























//using System.ComponentModel.DataAnnotations;

//namespace BankRegister.Models
//{
//    public class Person
//    {
//        public int Id { get; set; }

//        [Required]
//        public string Name { get; set; }

//        [Required, Phone]
//        public string Mobile { get; set; }

//        [Required, EmailAddress]
//        public string Email { get; set; }

//        [Required]
//        public string Gender { get; set; }

//        public bool IsDeleted { get; set; } = false; // (isdelete is used for Soft delete) like no need to create a new page for this-popup used
//    }
//}
