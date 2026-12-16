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

        private bool isVisible = true;
        public bool IsVisible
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
                if (selectedStudent != value)
                {
                    selectedStudent = value;
                    OnPropertyChanged();
                }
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

        private string studentName;
        public string StudentName
        {
            get => studentName;
            set
            {
                if (studentName != value)
                {
                    studentName = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand RegisterStudentCommand { get; }
        public ICommand RemoveStudentCommand { get; }
        public ICommand SearchStudentsCommand { get; }

        public StudentViewModel()
        {
            RegisterStudentCommand = 
                new RelayCommand(RegisterStudent);
            RemoveStudentCommand = 
                new RelayCommand(RemoveStudent);
            SearchStudentsCommand = 
                new RelayCommand(SearchStudents);
        }

        private void RegisterStudent()
        {
            var student = new Student
            {
                StudentId = StudentId,
                StudentName = StudentName,
                IsVisible = true
            };

            allStudents.Add(student);

            if(!isFiltering || student.IsVisible)
            {
                Students.Add(student);
            }

            StudentId = 0;
            StudentName = string.Empty;
            IsVisible = true;

            OnPropertyChanged(nameof(StudentId));
            OnPropertyChanged(nameof(StudentName));
            OnPropertyChanged(nameof(IsVisible));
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

        private void SearchStudents()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                isFiltering = false;
                Students.Clear();
                foreach (var student in allStudents)
                {
                    Students.Add(student);
                }
            }
            else
            {
                isFiltering = true;
                var filteredStudents = allStudents
                    .Where(s => s.StudentName.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();
                Students.Clear();
                foreach (var student in filteredStudents)
                {
                    Students.Add(student);
                }
            }

            OnPropertyChanged(nameof(IsVisible));
        }
    }
}
