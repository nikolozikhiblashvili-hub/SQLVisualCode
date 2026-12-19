using Microsoft.Data.SqlClient;
using SQL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SQL.Repository
{
    internal class SubjectRepository
    {
        string connectionString = "Server=N2Ki; Database=School; Trusted_Connection=True; TrustServerCertificate=True;";


        public List<Subject> GetAllSubjects()
        {
            List<Subject> subjects = new List<Subject>();
            using var connection = new SqlConnection(connectionString);

            var command = new SqlCommand("SELECT * FROM Subjects", connection);

            connection.Open();

            using var reader = command.ExecuteReader();


            while (reader.Read())
            {
                subjects.Add(MapSubject(reader));
            }

            return subjects;
        }

        public Subject GetById(int id)
        {

            var query = "select * from Subjects  where Id=@Id";

            using var connection = new SqlConnection(connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            connection.Open();

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return MapSubject(reader);
            }
            else
            {
                Console.WriteLine("No subject found with the given Id.");
            }
            return null;
        }

        public int AddSubject(Subject subject   )
        {

            using var connection = new SqlConnection(connectionString);



            var query = "INSERT INTO Subjects (Name) VALUES (@Name)";
            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", subject.Name);



            connection.Open();

            int rowsAffected = command.ExecuteNonQuery();
            Console.WriteLine($"{rowsAffected} row(s) inserted.");
            return rowsAffected;
        }
        public int DeleteSubject(int id)
        {
            using var connection = new SqlConnection(connectionString);
            var query = "DELETE FROM Subjects WHERE Id=@Id";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            connection.Open();
            int rowsAffected = command.ExecuteNonQuery();
            Console.WriteLine($"{rowsAffected} row(s) deleted.");
            return rowsAffected;
        }
        private Subject MapSubject(SqlDataReader reader)
        {
            Subject sub = new();
            sub.Id = Convert.ToInt32(reader["Id"]);
            sub.Name = reader["Name"].ToString();
            return sub;
        }
    }
}

          

