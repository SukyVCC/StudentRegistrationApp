using System.Collections.Generic;
using System.Data.SQLite;
using StudentRegistrationApp.Models;
using System.Linq;
using StudentRegistrationApp.Data;

public class CourseDB
{
    private const string ConnectionString = "Data Source=CourseRegistration.db";

    public static void InitializeDatabase()
    {
        // Connect to the SQLite database and create the Courses table if it doesn't exist
        // And populate it with seed data from the SeedData class
        using (var connection = new SQLiteConnection(ConnectionString))
        {
            connection.Open();
            string createTableQuery = @"
                CREATE TABLE IF NOT EXISTS Courses (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    CourseCode TEXT NOT NULL,
                    CourseName TEXT NOT NULL,
                    CourseCredits INTEGER NOT NULL,
                    IsVisible INTEGER NOT NULL
                )";
            string insertSeedDataQuery = @"
                INSERT INTO Courses (CourseCode, CourseName, CourseCredits, IsVisible)
                VALUES (@CourseCode, @CourseName, @CourseCredits, @IsVisible)";
            using (var command = new SQLiteCommand(createTableQuery, connection))
            {
                command.ExecuteNonQuery();
            }
            foreach (var course in SeedData.GetCourses())
            {
                using (var command = new SQLiteCommand(insertSeedDataQuery, connection))
                {
                    command.Parameters.AddWithValue("@CourseCode", course.CourseCode);
                    command.Parameters.AddWithValue("@CourseName", course.CourseName);
                    command.Parameters.AddWithValue("@CourseCredits", course.CourseCredits);
                    command.Parameters.AddWithValue("@IsVisible", course.IsVisible);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}