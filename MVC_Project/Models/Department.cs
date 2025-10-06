namespace MVC_Project.Models
{
    public class Department
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Manager { get; set; }

        //========================================
        //nav prop
        public virtual List<Student>? students { get; set; } = new List<Student>();//[1:M]
        public virtual List<Instructor>? instructors { get; set; } = new List<Instructor>();//[1:M]
    }
}
