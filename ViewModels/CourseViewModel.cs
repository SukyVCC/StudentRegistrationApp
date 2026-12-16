using StudentRegistrationApp.Commands;
using StudentRegistrationApp.Models;
using StudentRegistrationApp.ViewModels;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Windows.UI.Xaml;
using StudentRegistrationApp.Data;

namespace StudentRegistrationApp.ViewModels
{
    

    public class CourseViewModel : INotifyPropertyChanged
    {
        // use data from the database to populate the courses collection
        public void LoadCoursesFromDatabase()
        {
            try
            {
                CourseDB.InitializeDatabaseAsync();
                var coursesFromDb = CourseDB.GetCoursesFromDatabase();
                allCourses.Clear();
                Courses.Clear();
                foreach (var course in coursesFromDb)
                {
                    allCourses.Add(course);
                    if (course.IsVisible)
                    {
                        Courses.Add(course);
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle the exception (e.g., log it, show an error message)
                Console.WriteLine(new InvalidOperationException("Failed to load courses from the database.", ex));

                // Fallback to seed data if database loading fails
                var courses = SeedData.GetCourses();
                allCourses.Clear();
                Courses.Clear();
                foreach (var course in courses)
                {
                    allCourses.Add(course);
                    if (course.IsVisible)
                    {
                        Courses.Add(course);
                    }
                }
            }
        }

        public ObservableCollection<Course> Courses
        {
            get;
        }
              = new ObservableCollection<Course>();

        private readonly ObservableCollection<Course> allCourses =
            new ObservableCollection<Course>();

        private bool isFiltering;

        private string courseCode;
        public string CourseCode
        {
            get => courseCode;
            set
            {
                courseCode = value;
                OnPropertyChanged();
            }
        }

        private string courseName;
        public string CourseName
        {
            get => courseName;
            set
            {
                courseName = value;
                OnPropertyChanged();
            }
        }

        private int courseCredits;
        public int CourseCredits
        {
            get => courseCredits;
            set
            {
                courseCredits = value;
                OnPropertyChanged();
            }
        }

        private bool isVisible;
        public bool IsVisible
        {
            get => isVisible;
            set
            {
                isVisible = value;
                OnPropertyChanged();
            }
        }

        private Course selectedCourse;
        public Course SelectedCourse
        {
            get => selectedCourse;
            set
            {
                selectedCourse = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(RemoveCourseButtonVisibility));
            }
        }

        private string searchText;
        public string SearchText
        {
            get => searchText;
            set
            {
                searchText = value;
                OnPropertyChanged();
            }
        }

        public Visibility RemoveCourseButtonVisibility =>
            SelectedCourse != null ? Visibility.Visible : Visibility.Collapsed;

        public ICommand SearchCoursesCommand { get; }

        public ICommand RemoveCourseCommand { get; }

        public ICommand RegisterCourseCommand { get; }

        public CourseViewModel()
        {
            RegisterCourseCommand =
                new RelayCommand(RegisterCourse);
            RemoveCourseCommand =
                new RelayCommand(RemoveCourse);
            SearchCoursesCommand =
                new RelayCommand(SearchCourses);
        }

        private void RemoveCourse()
        {
            if (SelectedCourse != null)
            {
                Courses.Remove(SelectedCourse);
                allCourses.Remove(SelectedCourse);
                SelectedCourse = null;
            }
        }

        private void RegisterCourse()
        {
            var course = new Course
            {
                CourseCode = CourseCode,
                CourseName = CourseName,
                CourseCredits = CourseCredits,
                IsVisible = true
            };

            allCourses.Add(course);

            if (!isFiltering || CourseMatchesSearch(course, SearchText))
            {
                Courses.Add(course);
            }

            CourseCode = "";
            CourseName = "";
            CourseCredits = 0;
            IsVisible = true;

            OnPropertyChanged(nameof(CourseCode));
            OnPropertyChanged(nameof(CourseName));
            OnPropertyChanged(nameof(CourseCredits));
            OnPropertyChanged(nameof(IsVisible));
        }

        private void SearchCourses()
        {
            // changes the visibility of courses based on the search text
            isFiltering = !string.IsNullOrWhiteSpace(SearchText);

            Courses.Clear();

            foreach (var course in allCourses)
            {
                course.IsVisible = CourseMatchesSearch(course, SearchText);

                if (course.IsVisible)
                {
                    Courses.Add(course);
                }
            }

            OnPropertyChanged(nameof(IsVisible));
        }

        private static bool CourseMatchesSearch(Course course, string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                return true;
            }

            var query = searchText.Trim();
            return (course.CourseCode?.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0) ||
                   (course.CourseName?.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(
            [CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }

    }
}
