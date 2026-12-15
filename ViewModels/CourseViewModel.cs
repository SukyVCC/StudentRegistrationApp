using StudentRegistrationApp.Commands;
using StudentRegistrationApp.Models;
using StudentRegistrationApp.ViewModels;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Windows.UI.Xaml;

namespace StudentRegistrationApp.ViewModels
{
    public class CourseViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Course> Courses
        {
            get;
        }
              = new ObservableCollection<Course>();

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

        public Visibility RemoveCourseButtonVisibility =>
            SelectedCourse != null ? Visibility.Visible : Visibility.Collapsed;

        public ICommand RemoveCourseCommand { get; }

        public ICommand RegisterCourseCommand { get; }

        public CourseViewModel()
        {
            RegisterCourseCommand =
                new RelayCommand(RegisterCourse);
            RemoveCourseCommand =
                new RelayCommand(RemoveCourse);

        }

        private void RemoveCourse()
        {
            if (SelectedCourse != null)
            {
                Courses.Remove(SelectedCourse);
                SelectedCourse = null;
            }
        }
        private void RegisterCourse()
        {
            Courses.Add(new Course
            {
                CourseCode = CourseCode,
                CourseName = CourseName
            });

            CourseCode = "";
            CourseName = "";

            OnPropertyChanged(nameof(CourseCode));
            OnPropertyChanged(nameof(CourseName));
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
