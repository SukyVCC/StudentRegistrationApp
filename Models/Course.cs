using System;
using System.Collections.Generic;
using System.Text;
using Windows.UI.Xaml;

namespace StudentRegistrationApp.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
        public int CourseCredits { get; set; }
        public bool IsVisible { get; set; } = true;
    }
}