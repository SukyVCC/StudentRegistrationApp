using Microsoft.Data.Sqlite;
using StudentRegistrationApp.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Storage;

public class StudentDB
{
    private const string ConnectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=CourseRegistration;Integrated Security=True";
    public static async void InitializeDatabaseAsync()
    {
        try
        {
            await ApplicationData.Current.LocalFolder.CreateFileAsync("./Data/studentRegistrationApp.db", CreationCollisionOption.OpenIfExists);
            string dbpath = System.IO.Path.Combine(ApplicationData.Current.LocalFolder.Path, "./Data/studentRegistrationApp.db");
            using (SqliteConnection db =
               new SqliteConnection($"Filename={dbpath}"))
            {
                db.Open();

                String tableCommand = "CREATE TABLE IF NOT " +
                    "EXISTS Students (Primary_Key INTEGER PRIMARY KEY, " +
                    "StudentId INTEGER NOT NULL, " +
                    "StudentName NVARCHAR(256) NOT NULL)";

                SqliteCommand createTable = new SqliteCommand(tableCommand, db);

                createTable.ExecuteReader();
            }
        }
        catch (Exception ex)
        {
            // Handle the exception (e.g., log it, show an error message)
            Console.WriteLine(new InvalidOperationException("Failed to initialize the database.", ex));
        }

    }

    public static List<Student> GetStudentsFromDatabase()
    {
        List<Student> students = new List<Student>();
        string dbpath = System.IO.Path.Combine(ApplicationData.Current.LocalFolder.Path, "./Data/studentRegistrationApp.db");
        using (SqliteConnection db =
           new SqliteConnection($"Filename={dbpath}"))
        {
            db.Open();
            SqliteCommand selectCommand = new SqliteCommand
                ("SELECT StudentId, StudentName FROM Students", db);
            SqliteDataReader query = selectCommand.ExecuteReader();
            while (query.Read())
            {
                int studentId = query.GetInt32(0);
                string studentName = query.GetString(1);
                students.Add(new Student { StudentId = studentId, StudentName = studentName });
            }
        }
        return students;
    }
}
