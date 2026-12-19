using Microsoft.Data.SqlClient;
using SQL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SQL.Repository
{
    internal class SubjectRepositroy
    {
        string connectionString = "Server=N2Ki; Database=School; Trusted_Connection=True; TrustServerCertificate=True;";
    

        public List<Student> GetAllStudents()
        {
            List<Student> students = new List<Student>();
            using var connection = new SqlConnection(connectionString);

            var command = new SqlCommand("SELECT * FROM Students", connection);

            connection.Open();

            using var reader = command.ExecuteReader();


            while (reader.Read())
            {
                students.Add(MapStudent(reader));
            }

            return students;
        }

        public Student GetById(int id)
        {

            var query = "select * from Students where Id=@Id";

            using var connection = new SqlConnection(connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            connection.Open();

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
              return  MapStudent(reader);
            }
            else
            {
                Console.WriteLine("No student found with the given Id.");
            }
            return null;
        }

        public int AddStudent(Student student)
        {

            using var connection = new SqlConnection(connectionString);



            var query = "INSERT INTO Students (FirstName, LastName, Age, Email) VALUES (@FirstName, @LastName, @Age, @Email)";
            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@FirstName", student.FirstName);
            command.Parameters.AddWithValue("@LastName", student.LastName);
            command.Parameters.AddWithValue("@Age", student.Age);
            command.Parameters.AddWithValue("@Email", student.Email);

            connection.Open();

            int rowsAffected = command.ExecuteNonQuery();
            Console.WriteLine($"{rowsAffected} row(s) inserted.");
            return rowsAffected;
        }

        public int DeleteStudent(int id)
        {
            using var connection = new SqlConnection(connectionString);
            var query = "DELETE FROM Students WHERE Id=@Id";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            connection.Open();
            int rowsAffected = command.ExecuteNonQuery();
            Console.WriteLine($"{rowsAffected} row(s) deleted.");
            return rowsAffected;
        }
        private Student MapStudent(SqlDataReader reader)
        {
            Student st = new();
            st.Id = Convert.ToInt32(reader["Id"]);
            st.FirstName = reader["FirstName"].ToString();
            st.LastName = reader["LastName"].ToString();
            st.Age = Convert.ToInt32(reader["Age"]);
            st.Email = reader["Email"].ToString();
            Console.WriteLine($"Id: {st.Id}, FirstName: {st.FirstName}, LastName: {st.LastName}, Age: {st.Age}, Email: {st.Email}");
            return st;  
        }
    }
}
