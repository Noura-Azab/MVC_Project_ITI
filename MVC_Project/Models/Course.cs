using System.ComponentModel.DataAnnotations;

namespace MVC_Project.Models
{
    public class Course
    {
        [Key]
        public int num { get; set; }
        public string Name { get; set; }
        public string Topic { get; set; }


        //=============================
        //nav prop:
        public virtual List<Course_Ins> Instructors_Teach_Courses { get; set; }  // [M:M]
        public virtual List<Student_Courses> course_Students { get; set; } = new List<Student_Courses>();//[M:M]
    }
}
