namespace StudentManager.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public int Age { get; set; }
        public string StudentCode { get; set; } = "";

        public string FullName
        {
            get { return FirstName + " " + LastName; }
        }
    }
}