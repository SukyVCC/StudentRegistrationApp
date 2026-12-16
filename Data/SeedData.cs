using System.Data.SQLite;
using StudentRegistrationApp.Models;
using System.Collections.Generic;

namespace StudentRegistrationApp.Data
{
    public class SeedData
    {
        // Course seed data
        public static List<Course> GetCourses()
        {
            return new List<Course>
            {
                new Course { CourseCode = "CS101", CourseName = "Introduction to Computer Science", CourseCredits = 3, IsVisible = true },
                new Course { CourseCode = "MATH201", CourseName = "Calculus I", CourseCredits = 4, IsVisible = true },
                new Course { CourseCode = "ENG301", CourseName = "English Literature", CourseCredits = 3, IsVisible = true },
                new Course { CourseCode = "HIST101", CourseName = "World History", CourseCredits = 3, IsVisible = true },
                new Course { CourseCode = "BIO201", CourseName = "Biology II", CourseCredits = 4, IsVisible = true }
            };
        }

        // Student seed data
        public static List<Student> GetStudents()
        {
            return new List<Student>
            {
                new Student { StudentId = 1, StudentName = "Alice Johnson", IsVisible = true, Courses = new List<Course>(){ new Course { CourseCode = "CS101", CourseName = "Introduction to Computer Science", CourseCredits = 3, IsVisible = true } } },
                new Student { StudentId = 2, StudentName = "Bob Smith", IsVisible = true, Courses = new List<Course>(){ new Course { CourseCode = "MATH201", CourseName = "Calculus I", CourseCredits = 4, IsVisible = true } } },
                new Student { StudentId = 3, StudentName = "Charlie Brown", IsVisible = true, Courses = new List<Course>(){ new Course { CourseCode = "ENG301", CourseName = "English Literature", CourseCredits = 3, IsVisible = true } } },
                new Student { StudentId = 4, StudentName = "Diana Prince", IsVisible = true, Courses = new List<Course>(){ new Course { CourseCode = "HIST101", CourseName = "World History", CourseCredits = 3, IsVisible = true } } },
                new Student { StudentId = 5, StudentName = "Ethan Hunt", IsVisible = true, Courses = new List<Course>(){ new Course { CourseCode = "BIO201", CourseName = "Biology II", CourseCredits = 4, IsVisible = true } } },
                new Student { StudentId = 6, StudentName = "Fiona Gallagher", IsVisible = true, Courses = new List<Course>(){ new Course { CourseCode = "CS101", CourseName = "Introduction to Computer Science", CourseCredits = 3, IsVisible = true } } },
                new Student { StudentId = 7, StudentName = "George Washington", IsVisible = true, Courses = new List<Course>(){ new Course { CourseCode = "MATH201", CourseName = "Calculus I", CourseCredits = 4, IsVisible = true } } },
                new Student { StudentId = 8, StudentName = "Hannah Montana", IsVisible = true, Courses = new List<Course>(){ new Course { CourseCode = "CS101", CourseName = "Introduction to Computer Science", CourseCredits = 3, IsVisible = true } } },
                new Student { StudentId = 9, StudentName = "Ian Fleming", IsVisible = true, Courses = new List<Course>(){ new Course { CourseCode = "MATH201", CourseName = "Calculus I", CourseCredits = 4, IsVisible = true } } },
                new Student { StudentId = 10, StudentName = "Jane Austen", IsVisible = true, Courses = new List<Course>(){ new Course { CourseCode = "ENG301", CourseName = "English Literature", CourseCredits = 3, IsVisible = true } } }
            };
        }
    }
}
