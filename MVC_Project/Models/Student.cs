using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MVC_Project.Data;

namespace MVC_Project.Models
{
    public class Student
    {
        [Key]
        public int ssn { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }
        public string ImageURL { get; set; }
        //========================================
        [ForeignKey(nameof(department))]
        public int? deptId { get; set; }//mandatory
        //========================================
        //nav prop:
        public virtual Department department { get; set; } //mandatory   [1:M]
        //=========================
        public virtual List<Student_Courses> student_Courses { get; set; } = new List<Student_Courses>();//[M:M]


        #region methods
        //ITIDbContext db = new ITIDbContext();
        //public List<Student> GetAll()
        //{
        //    if (db.students is not null)
        //        return db.students.ToList();
        //    return null;
        //}

        //public Student GetById(int id)
        //{
        //    return db.students.SingleOrDefault(std => std.ssn == id);
        //} 
        #endregion

    }
}
