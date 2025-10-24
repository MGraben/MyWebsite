using System.ComponentModel.DataAnnotations;

namespace MyWebsite.Models
{
    public class Person
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        public DateTime? CreatedDate { get; set; }
    }
}
