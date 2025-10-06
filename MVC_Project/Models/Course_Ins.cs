using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_Project.Models
{
    public class Course_Ins
    {
        #region FK    &    PK   compoitePK
        [ForeignKey(nameof(instructor))]
        public int Inst_SSN { get; set; } //from Instructor
        [ForeignKey(nameof(course))]
        public int Course_num { get; set; } //from Course
        #endregion
        public int Hours { get; set; }// the att on the relation ^^


        //nav prop:
        public virtual Instructor instructor { get; set; }
        public virtual Course course { get; set; }



    }
}
