using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;


namespace MidDotNet.Models

{
    public class AllowName : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value != null)
            {
                string name = value.ToString()!;
                if (name.Length > 60)
                {
                    return new ValidationResult(ErrorMessage ?? "Student name should be max 60 characters.");
                }
            }
            return ValidationResult.Success;
        }
    }

    public class AllowEmail : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value != null)
            {
                string email = value.ToString()!;
                if (!new EmailAddressAttribute().IsValid(email))
                {
                    return new ValidationResult(ErrorMessage ?? "Invalid email address.");
                }
            }
            return ValidationResult.Success;
        }
    }

    public class AllowCourseCode : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value != null)
            {
                string code = value.ToString()!;
                if (code.Length > 10)
                {
                    return new ValidationResult(ErrorMessage ?? "Course code must be max 10 characters.");
                }
            }
            return ValidationResult.Success;
        }
    }

    public class AllowCreditHours : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value != null)
            {
                int hours = (int)value;
                if (hours < 1 || hours > 4)
                {
                    return new ValidationResult(ErrorMessage ?? "Credit hours must be between 1 and 4.");
                }
            }
            return ValidationResult.Success;
        }
    }

    public class AllowedSemester : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value != null)
            {
                int fee = (int)value;
                if (fee < 5000 || fee > 10000)
                {
                    return new ValidationResult(ErrorMessage ?? "Semester fee must be between 5000 and 10000.");
                }
            }
            return ValidationResult.Success;
        }
    }



    public class Student
    {


        [Required(ErrorMessage = "Student name is required.")]
        [AllowName(ErrorMessage = "Student should in max 60 character")]
        public string name { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [AllowEmail(ErrorMessage = "need valid email address.")]
        public string email { get; set; }

        [Required(ErrorMessage = "course hours is required.")]
        [AllowCourseCode(ErrorMessage = "max 10 characters")]
        public int coursecode { get; set; }

        [Required(ErrorMessage = "credit hours is required.")]
        [AllowCreditHours(ErrorMessage = "between 1 and 4")]
        public int credithours { get; set; }

        [Required(ErrorMessage = "semester fee is required.")]
        [AllowedSemester(ErrorMessage = "between 5000 to 10000")]
        public int semesterfee { get; set; }
    }
}
