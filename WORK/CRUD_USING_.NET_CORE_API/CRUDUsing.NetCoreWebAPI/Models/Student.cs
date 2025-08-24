using System.ComponentModel.DataAnnotations;

namespace CRUDUsing.NetCoreWebAPI.Models
{

    public class Student
    {
        [Required]
        public int id { get; set; }
        [Required]
        public string studentName { get; set; }
        [Required]
        public string studentGender { get; set; }
        [Required]
        public int age { get; set; }
        [Required]
        public int standard { get; set; }
      
    }
}