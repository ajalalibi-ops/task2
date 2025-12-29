using Microsoft.Data.Sqlite;
using StudentManager.Models;
using System;
using System.Collections.Generic;

namespace StudentManager.Data
{
    public class StudentRepository : IDisposable
    {
        private SqliteConnection connection;

        public StudentRepository()
        {
            connection = new SqliteConnection("Data Source=students.db");
            connection.Open();
            CreateTable();
        }

        private void CreateTable()
        {
            var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Students (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName TEXT NOT NULL,
                    LastName TEXT NOT NULL,
                    Age INTEGER NOT NULL,
                    StudentCode TEXT NOT NULL
                )";
            command.ExecuteNonQuery();
        }

        public void AddStudent(Student student)
        {
            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Students (FirstName, LastName, Age, StudentCode)
                VALUES (@firstName, @lastName, @age, @studentCode)";

            command.Parameters.AddWithValue("@firstName", student.FirstName);
            command.Parameters.AddWithValue("@lastName", student.LastName);
            command.Parameters.AddWithValue("@age", student.Age);
            command.Parameters.AddWithValue("@studentCode", student.StudentCode);

            command.ExecuteNonQuery();
        }

        public List<Student> GetAllStudents()
        {
            var students = new List<Student>();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Students ORDER BY Id";

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    var student = new Student
                    {
                        Id = reader.GetInt32(0),
                        FirstName = reader.GetString(1),
                        LastName = reader.GetString(2),
                        Age = reader.GetInt32(3),
                        StudentCode = reader.GetString(4)
                    };
                    students.Add(student);
                }
            }

            return students;
        }

        public bool DeleteStudent(int id)
        {
            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Students WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);

            return command.ExecuteNonQuery() > 0;
        }

        public int GetStudentCount()
        {
            var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM Students";
            var result = command.ExecuteScalar();
            return Convert.ToInt32(result);
        }

        public void Dispose()
        {
            if (connection != null)
            {
                connection.Close();
                connection.Dispose();
            }
        }
    }
}