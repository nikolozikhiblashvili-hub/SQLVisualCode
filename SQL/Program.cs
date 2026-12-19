using Microsoft.Data.SqlClient;
using SQL.Models;
using SQL.Repository;

namespace SQL
{
    internal class Program
    {
        static void Main(string[] args)
        {

            ///STUDENT MENU
            /*
            //StudentRepositroy studentRepositroy = new StudentRepositroy();

            //var students = studentRepositroy.GetAllStudents();
            //foreach (var item in students)
            //{
            //    Console.WriteLine(item);
            //}

            ////add
            //Student newStudent = new Student();


            //Console.WriteLine("Name:");
            //newStudent.FirstName = Console.ReadLine();
            //Console.WriteLine("Last Name:");
            //newStudent.LastName = Console.ReadLine();
            //Console.WriteLine("Age:");
            //newStudent.Age = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Email:");
            //newStudent.Email = Console.ReadLine();
            //int rowsAffected = studentRepositroy.AddStudent(newStudent);
            //Console.WriteLine($"{rowsAffected} row(s) inserted.");

            ////addById

            //Console.WriteLine("Enter the Id of the student you want to retrieve:");
            //int finalId = int.Parse(Console.ReadLine());
            //var student=studentRepositroy.GetById(finalId);
            //Console.WriteLine(student);

            //delete
            Console.WriteLine("Enter the Id of the student you want to delete:");
            int deleteId = int.Parse(Console.ReadLine());
            StudentRepository.DeleteStudent(deleteId);
            */


            /// SUBJECT MENU
            /*
            SubjectRepository subjectRepository = new SubjectRepository ();

            var Subject = subjectRepository.GetAllSubjects();
            foreach (var item in Subject)
            {
                Console.WriteLine(item);
            }

            //add
            Subject newSubject = new Subject();


            Console.WriteLine("ADD Name of the subject:");
            newSubject.Name = Console.ReadLine();

            int rowsAffected = subjectRepository.AddSubject(newSubject);
            Console.WriteLine($"{rowsAffected} row(s) inserted.");

            //addById

            Console.WriteLine("Enter the Id of the subject you want to retrieve:");
            int finalId = int.Parse(Console.ReadLine());
            var student = subjectRepository.GetById(finalId);
            Console.WriteLine(student);


            //delete
            Console.WriteLine("Enter the Id of the subject you want to delete:");
            int deleteId = int.Parse(Console.ReadLine());
            SubjectRepository.DeleteSubject(deleteId);
            */

            /// TEACHER MENU

            TeacherRepository TeacherRepository = new TeacherRepository();

            var Subject = TeacherRepository.GetAllTeachers();
            foreach (var item in Subject)
            {
                Console.WriteLine(item);
            }

            //add
            Teacher newTeacher = new Teacher();


            Console.WriteLine("ADD Name of the teacher:");
            newTeacher.FirstName = Console.ReadLine();
            Console.WriteLine("ADD Last Name of the teacher:");
            newTeacher.LastName = Console.ReadLine();

            int rowsAffected = TeacherRepository.AddTeacher(newTeacher);
            Console.WriteLine($"{rowsAffected} row(s) inserted.");

            //addById

            Console.WriteLine("Enter the Id of the teacher you want to retrieve:");
            int finalId = int.Parse(Console.ReadLine());
            var Teacher = TeacherRepository.GetById(finalId);
            Console.WriteLine(Teacher);

            //delete
            Console.WriteLine("Enter the Id of the teacher you want to delete:");
            int deleteId = int.Parse(Console.ReadLine());
            TeacherRepository.DeleteTeacher(deleteId);
        }
    }
}
