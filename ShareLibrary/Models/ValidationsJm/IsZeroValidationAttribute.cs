using System.ComponentModel.DataAnnotations;

namespace ShareLibrary.Models.ValidationsJm
{
    public class IsZeroValidationAttribute : ValidationAttribute
    {
        public IsZeroValidationAttribute()
        {
            ErrorMessage = "Please select an item in the list.";
        }

        public override bool IsValid(object? value)
        {
            if (value is int port)
            {
                if (port <= 0)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
