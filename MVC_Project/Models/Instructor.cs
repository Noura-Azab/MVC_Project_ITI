using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_Project.Models
{
    public class Instructor
    {
        [Key]
        public int SSN { get; set; }
        public string Name { get; set; }
        public string? Address { get; set; }
        public int Salary { get; set; }
        public int Age { get; set; }
        public int Degree { get; set; }//ASK
        //==================================

        [ForeignKey(nameof(department))]
        public int deptId { get; set; }//must modify OnDeleteCascade ^^ to /noAction
        //===================================
        //nav prop
        public virtual Department department { get; set; }//mandatory   [1:M]
        public virtual List<Course_Ins> Courses_Instructors_Give { get; set; }  // [M:M]

    }
}
