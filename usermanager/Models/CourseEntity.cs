 
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace usermanager.Models
{
    [Table("Courses")]
    public class CourseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public int Credits { get; set; }

        // 1. Foreign Key Property (points to Universities table's Id)
        public int UniversityId { get; set; }

        // 2. Navigation Property (allows C# to easily load the parent University object)
        [ForeignKey("UniversityId")]
        public CollegeEntity University { get; set; } = null!;
    }
}
