using Microsoft.Data.SqlClient;
using SQL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SQL.Repository
{
    internal class TeacherRepository
    {
        string connectionString = "Server=N2Ki; Database=School; Trusted_Connection=True; TrustServerCertificate=True;";


        public List<Teacher> GetAllTeachers()
        {
            List<Teacher> teachers = new List<Teacher>();
            using var connection = new SqlConnection(connectionString);

            var command = new SqlCommand("SELECT * FROM Teachers", connection);

            connection.Open();

            using var reader = command.ExecuteReader();


            while (reader.Read())
            {
                teachers.Add(MapTeacher(reader));
            }

            return teachers;
        }

        public Teacher GetById(int id)
        {

            var query = "select * from Teachers where Id=@Id";

            using var connection = new SqlConnection(connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            connection.Open();

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return MapTeacher(reader);
            }
            else
            {
                Console.WriteLine("No teacher found with the given Id.");
            }
            return null;
        }

        public int AddTeacher(Teacher teacher)
        {

            using var connection = new SqlConnection(connectionString);



            var query = "INSERT INTO Teachers (FirstName, LastName) VALUES (@FirstName, @LastName)";
            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@FirstName", teacher.FirstName);
            command.Parameters.AddWithValue("@LastName", teacher.LastName);


            connection.Open();

            int rowsAffected = command.ExecuteNonQuery();
            Console.WriteLine($"{rowsAffected} row(s) inserted.");
            return rowsAffected;
        }

         public int DeleteTeacher(int id)
        {
            using var connection = new SqlConnection(connectionString);
            var query = "DELETE FROM Teachers WHERE Id=@Id";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            connection.Open();
            int rowsAffected = command.ExecuteNonQuery();
            Console.WriteLine($"{rowsAffected} row(s) deleted.");
            return rowsAffected;
        }

        private Teacher MapTeacher(SqlDataReader reader)
        {
            Teacher t = new();
            t.Id = Convert.ToInt32(reader["Id"]);
            t.FirstName = reader["FirstName"].ToString();
            t.LastName = reader["LastName"].ToString();

            Console.WriteLine($"Id: {t.Id}, FirstName: {t.FirstName}, LastName: {t.LastName}");
            return t;
        }
    }
}
