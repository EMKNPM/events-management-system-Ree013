using System.ComponentModel.DataAnnotations;

namespace Concerts6.Models
{
    public class Events
    {
        public int Id { get; set; }

        [Required]
        public string EventName { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public DateTime EventDateTime { get; set; }

     
    }
}
