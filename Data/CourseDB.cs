using Microsoft.Data.Sqlite;
using StudentRegistrationApp.Data;
using StudentRegistrationApp.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using Windows.Storage;


public class CourseDB
{
    // private const string ConnectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=CourseRegistration;Integrated Security=True";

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
                    "EXISTS Courses (Primary_Key INTEGER PRIMARY KEY, " +
                    "CourseCode NVARCHAR(256) NOT NULL, " +
                    "CourseName NVARCHAR(256) NOT NULL, " +
                    "CourseCredits INTEGER NOT NULL, " +
                    "IsVisible BOOLEAN NOT NULL DEFAULT 1)";

                SqliteCommand createTable = new SqliteCommand(tableCommand, db);

                createTable.ExecuteReader();
            }
        }
        catch (Exception ex)
        {
            // Handle the exception (e.g., log it, show an error message)
            Console.WriteLine(new InvalidOperationException("Failed to find database.", ex));
        }
    }

    public static void AddCourse(string inputText)
    {
        string dbpath = System.IO.Path.Combine(ApplicationData.Current.LocalFolder.Path, "./Data/studentRegistrationApp.db");
        using (SqliteConnection db =
          new SqliteConnection($"Filename={dbpath}"))
        {
            SQLitePCL.Batteries.Init();
            db.Open();

            SqliteCommand insertCommand = new SqliteCommand();
            insertCommand.Connection = db;

            // Use parameterized query to prevent SQL injection attacks
            insertCommand.CommandText = "INSERT INTO Courses (CourseCode, CourseName, CourseCredits, IsVisible) VALUES (@CourseCode, @CourseName, @CourseCredits, @IsVisible)";
            insertCommand.Parameters.AddWithValue("@CourseCode", inputText);
            insertCommand.Parameters.AddWithValue("@CourseName", inputText);
            insertCommand.Parameters.AddWithValue("@CourseCredits", 3);
            insertCommand.Parameters.AddWithValue("@IsVisible", true);

            insertCommand.ExecuteReader();
        }

    }

    public static List<String> GetCourseCodes()
    {
        List<String> entries = new List<string>();

        string dbpath = System.IO.Path.Combine(ApplicationData.Current.LocalFolder.Path, "./Data/studentRegistrationApp.db");
        using (SqliteConnection db =
           new SqliteConnection($"Filename={dbpath}"))
        {
            db.Open();

            SqliteCommand selectCommand = new SqliteCommand
                ("SELECT CourseCode FROM Courses", db);

            SqliteDataReader query = selectCommand.ExecuteReader();

            while (query.Read())
            {
                entries.Add(query.GetString(0));
            }
        }

        return entries;
    }

    public static List<Course> GetCoursesFromDatabase()
    {
        var courses = new List<Course>();
        string dbpath = System.IO.Path.Combine(ApplicationData.Current.LocalFolder.Path, "./Data/studentRegistrationApp.db");
        using (var connection = new SQLiteConnection($"Filename={dbpath}"))
        {
            connection.Open();
            string selectQuery = "SELECT CourseCode, CourseName, CourseCredits, IsVisible FROM Courses";
            using (var command = new SQLiteCommand(selectQuery, connection))
            {
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var course = new Course
                        {
                            CourseCode = reader.GetString(0),
                            CourseName = reader.GetString(1),
                            CourseCredits = reader.GetInt32(2),
                            IsVisible = reader.GetBoolean(3)
                        };
                        courses.Add(course);
                    }
                }
            }
        }
        return courses;
    }
}