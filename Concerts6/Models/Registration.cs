using System.ComponentModel.DataAnnotations;

namespace Concerts6.Models
{
    public class Registration
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Surname { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public int EventId { get; set; }

        public Events? Event { get; set; }
    }
}