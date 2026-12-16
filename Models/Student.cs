using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentRegistrationApp.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public bool IsVisible { get; set; }
        public List<Course> Courses { get; set; } = new List<Course>();
        public string CourseList
        {
            get
            {
                if (Courses != null && Courses.Count > 0)
                {
                    return string.Join(", ", Courses.Select(c => c.CourseCode));
                }
                else
                {
                    return "N/A";
                }
            }
        }
    }
}
