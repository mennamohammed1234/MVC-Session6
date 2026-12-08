using System.ComponentModel.DataAnnotations;
using WebApplication2.Entites;

namespace WebApplication2.ModelViews.Member
{
    public class CreateMemberViewModel
    {
        public int Id { get; set; }

        public IFormFile photo { get; set; } = null!;
        public string Name { get; set; } = null!;

        [Required]
        [EmailAddress]

        public string Email { get; set; } = null!;

        [Required]
        [RegularExpression(@"^01[0125][0-9]{8}", ErrorMessage = "invalid phone number")]
        public string Phone { get; set; } = null!;

        public Gender Gender { get; set; } 
        public DateTime DateOfBirth { get; set; } 
        public string BuildingNumber { get; set; } = null!;
        public string Street { get; set; } = null!;
        public string City { get; set; } = null!;
    }
}
