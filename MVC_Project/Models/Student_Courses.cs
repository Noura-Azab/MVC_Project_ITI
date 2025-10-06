using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_Project.Models
{
    public class Student_Courses
    {
        #region fk   &   composite pk
        [ForeignKey(nameof(student))] //student  : the nav prop below
        public int Std_ssn { get; set; }//from student
        //---------------
        [ForeignKey(nameof(course))]
        public int Course_num { get; set; }//from course
        #endregion
        public int Grade { get; set; }

        // nav prop:
        public virtual Student student { get; set; }
        public virtual Course course { get; set; }
    }
}
