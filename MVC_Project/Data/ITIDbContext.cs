using MVC_Project.Models;
using Microsoft.EntityFrameworkCore;

namespace MVC_Project.Data
{
    public class ITIDbContext :DbContext
    {
        public DbSet<Student> students { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Course_Ins> Courses_Instructors { get; set; }
        public DbSet<Student_Courses> Student_Courses { get; set; }






        //======================================
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=ITI_MVC;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region old Approach
            ////configuration   Fluent Api
            ////composite PK:
            //modelBuilder.Entity<Course_Ins>()
            //            .HasKey(ci => new { ci.Inst_SSN , ci.Course_num});


            //modelBuilder.Entity<Instructor>()
            //            .HasMany(ins => ins.Courses_Instructors_Give)
            //            .WithOne(ci => ci.instructor)
            //            .HasForeignKey(ci => ci.Inst_SSN);
            //modelBuilder.Entity<Course>()
            //            .HasMany(C => C.Instructors_Teach_Courses)
            //            .WithOne(ci => ci.course)
            //            .HasForeignKey(ci => ci.Course_num);



            //===========================
            //modelBuilder.Entity<Student_Courses>()
            //            .HasKey(sc => new {sc.Std_ssn , sc.Course_num });

            //modelBuilder.Entity<Student>()
            //            .HasMany(s => s.student_Courses)
            //            .WithOne(sc => sc.student)
            //            .HasForeignKey(sc => sc.Std_ssn);

            //modelBuilder.Entity<Course>()
            //            .HasMany(c => c.course_Students)//c.course_Students     nav
            //            .WithOne(sc => sc.course) //sc.course     nav
            //            .HasForeignKey(sc => sc.Course_num); 
            #endregion

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(Course).Assembly);



            base.OnModelCreating(modelBuilder);
        }
    }
}