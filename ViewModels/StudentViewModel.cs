using StudentRegistrationApp.Commands;
using StudentRegistrationApp.Data;
using StudentRegistrationApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Windows.UI.Xaml;

namespace StudentRegistrationApp.ViewModels
{
    public class StudentViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(
            [CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }

        public ObservableCollection<Student> Students { get; } 
            = new ObservableCollection<Student>();

        private readonly ObservableCollection<Student> allStudents = 
            new ObservableCollection<Student>();

        public void LoadStudentsFromDatabase()
        {
            AddStudentModalVisibility = Visibility.Collapsed;
            try 
            { 
                StudentDB.InitializeDatabaseAsync();
                var studentsFromDb = StudentDB.GetStudentsFromDatabase();
                allStudents.Clear();
                Students.Clear();
                foreach (var student in studentsFromDb)
                {
                    allStudents.Add(student);
                    if (student.IsVisible)
                    {
                        Students.Add(student);
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle the exception (e.g., log it, show an error message)
                Console.WriteLine(new InvalidOperationException("Failed to find database.", ex));

                // Fallback to seed data if database loading fails
                var students = SeedData.GetStudents();
                allStudents.Clear();
                Students.Clear();
                foreach (var student in students)
                {
                    allStudents.Add(student);
                    if (student.IsVisible)
                    {
                        Students.Add(student);
                    }
                }
            }
        }

        private bool isFiltering;
        private string searchText;
        public string SearchText
        {
            get => searchText;
            set
            {
                if (searchText != value)
                {
                    searchText = value;
                    OnPropertyChanged();
                    //SearchStudents();
                }
            }
        }

        private Visibility isVisible;
        public Visibility IsVisible
        {
            get => isVisible;
            set
            {
                if (isVisible != value)
                {
                    isVisible = value;
                    OnPropertyChanged();
                }
            }
        }

        private Student selectedStudent;
        public Student SelectedStudent
        {
            get => selectedStudent;
            set
            {
                selectedStudent = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(RemoveStudentButtonVisibility));
            }
        }

        private int studentId;
        public int StudentId
        {
            get => studentId;
            set
            {
                if (studentId != value)
                {
                    studentId = value;
                    OnPropertyChanged();
                }
            }
        }

        private Visibility addStudentModalVisibility;
        public Visibility AddStudentModalVisibility 
        {
            get => addStudentModalVisibility;
            set {
                addStudentModalVisibility = value;
                OnPropertyChanged();
            }
        }

        private string studentName;
        public string StudentName
        {
            get => studentName;
            set
            {
                if (studentName != value)
                {
                    studentName = value;
                }
            }
        }

        private string courseList;
        public string CourseList
        {
            get => courseList;
            set
            {
                if (courseList != value)
                {
                    courseList = value;
                    OnPropertyChanged();
                }
            }
        }

        // Ideally, this reads the Course DB and makes a list of all courses available for registration
        // For now, this is hardcoded for demonstration purposes
        public List<String> AllCourses { get; set; } = new List<string>
        {
            "Computer Science",
            "Mathematics",
            "English Literature",
            "History",
            "Biology", 
            "Physics"
        };


        public Visibility RemoveStudentButtonVisibility =>
            SelectedStudent != null ? Visibility.Visible : Visibility.Collapsed;
        public Visibility WarningTextblockVisibility =>
            string.IsNullOrWhiteSpace(StudentName) ?  Visibility.Visible : Visibility.Collapsed;

        public ICommand RegisterStudentCommand { get; }
        public ICommand RemoveStudentCommand { get; }
        public ICommand SearchStudentsCommand { get; }
        public ICommand AddStudentModalVisibilityCommand { get; }

        public StudentViewModel()
        {
            RegisterStudentCommand = 
                new RelayCommand(RegisterStudent);
            RemoveStudentCommand = 
                new RelayCommand(RemoveStudent);
            SearchStudentsCommand = 
                new RelayCommand(SearchStudents);
            AddStudentModalVisibilityCommand =
                new RelayCommand(ToggleAddStudentModalVisibility);
        }

        private void RegisterStudent()
        {
            var student = new Student
            {
                StudentId = StudentId,
                StudentName = StudentName,
                Courses = new List<Course>()
            };

            if (string.IsNullOrEmpty(student.StudentName))
            {
                return;
            }   

            allStudents.Add(student);

            if(!isFiltering || student.IsVisible)
            {
                Students.Add(student);
            }

            StudentId = 0;
            StudentName = string.Empty;
            IsVisible = Visibility.Visible;
            CourseList = string.Empty;
            AddStudentModalVisibility = Visibility.Collapsed;

            OnPropertyChanged(nameof(StudentId));
            OnPropertyChanged(nameof(StudentName));
            OnPropertyChanged(nameof(CourseList));
            OnPropertyChanged(nameof(IsVisible));
            OnPropertyChanged(nameof(AddStudentModalVisibility));
        }

        private void RemoveStudent()
        {
            if (SelectedStudent != null)
            {
                Students.Remove(SelectedStudent);
                allStudents.Remove(SelectedStudent);
                SelectedStudent = null;
            }
        }

        private static bool StudentMatchesSearch(Student student, string searchText)
        {
            if (string.IsNullOrEmpty(searchText))
            {
                return true;
            }

            var query = searchText.Trim();
            string idString = student.StudentId.ToString();

            return (student.StudentName?.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0) || 
                (idString?.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        private void SearchStudents()
        {
            isFiltering = !string.IsNullOrWhiteSpace(SearchText);
            Students.Clear();

            foreach (var student in allStudents)
            {
                bool visibleBool = StudentMatchesSearch(student, SearchText);
                IsVisible = visibleBool ? Visibility.Visible : Visibility.Collapsed;

                if (visibleBool)
                {
                    Students.Add(student);
                }
            }

            OnPropertyChanged(nameof(IsVisible));
        }

        private void ToggleAddStudentModalVisibility()
        {
            AddStudentModalVisibility = (AddStudentModalVisibility == Visibility.Visible) ? Visibility.Collapsed : Visibility.Visible;
        }
    }
}
