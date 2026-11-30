using System.ComponentModel.DataAnnotations;

namespace CoursesApi.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Crs_name { get; set; }

        [Required]
        [MaxLength(150)]
        public string crs_desc { get; set; }

        public int? Duration { get; set; }   // بيقبل null
    }
}