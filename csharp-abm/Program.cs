using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentManagement
{
    class Program
    {
        private static List<Student> students = new List<Student>();
        private static int nextId = 1;

        static void Main(string[] args)
        {
            Console.WriteLine("=== Student Management System ===");
            Console.WriteLine("Welcome to the Didactic Game - Student ABM");
            Console.WriteLine();

            // Add some sample students
            AddSampleStudents();

            bool running = true;
            while (running)
            {
                ShowMenu();
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        RegisterNewStudent();
                        break;
                    case "2":
                        ViewStudentList();
                        break;
                    case "3":
                        UpdateStudent();
                        break;
                    case "4":
                        DeleteStudent();
                        break;
                    case "5":
                        Console.WriteLine("Thank you for using Student Management System!");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }

                if (running)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        private static void ShowMenu()
        {
            Console.WriteLine("=== MENU ===");
            Console.WriteLine("1. Register new student");
            Console.WriteLine("2. View student list");
            Console.WriteLine("3. Update student");
            Console.WriteLine("4. Delete student");
            Console.WriteLine("5. Exit");
            Console.WriteLine();
            Console.Write("Select an option (1-5): ");
        }

        private static void RegisterNewStudent()
        {
            Console.WriteLine("\n=== REGISTER NEW STUDENT ===");
            
            Console.Write("Enter student name: ");
            string? name = Console.ReadLine();
            
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Error: Name cannot be empty.");
                return;
            }

            Console.Write("Enter student age: ");
            string? ageInput = Console.ReadLine();
            
            if (!int.TryParse(ageInput, out int age) || age < 1 || age > 120)
            {
                Console.WriteLine("Error: Please enter a valid age (1-120).");
                return;
            }

            Student newStudent = new Student(nextId++, name.Trim(), age);
            students.Add(newStudent);
            
            Console.WriteLine($"\n✅ Student registered successfully!");
            Console.WriteLine($"Student: {newStudent}");
        }

        private static void ViewStudentList()
        {
            Console.WriteLine("\n=== STUDENT LIST ===");
            
            if (students.Count == 0)
            {
                Console.WriteLine("No students registered yet.");
                return;
            }

            Console.WriteLine($"Total students: {students.Count}");
            Console.WriteLine(new string('-', 50));
            
            foreach (var student in students)
            {
                Console.WriteLine(student);
            }
        }

        private static void UpdateStudent()
        {
            Console.WriteLine("\n=== UPDATE STUDENT ===");
            
            if (students.Count == 0)
            {
                Console.WriteLine("No students to update.");
                return;
            }

            Console.Write("Enter student ID to update: ");
            string? idInput = Console.ReadLine();
            
            if (!int.TryParse(idInput, out int id))
            {
                Console.WriteLine("Error: Please enter a valid ID.");
                return;
            }

            Student? student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                Console.WriteLine($"Error: Student with ID {id} not found.");
                return;
            }

            Console.WriteLine($"Current student: {student}");
            Console.WriteLine();

            Console.Write("Enter new name (or press Enter to keep current): ");
            string? newName = Console.ReadLine();
            
            if (!string.IsNullOrWhiteSpace(newName))
            {
                student.Name = newName.Trim();
            }

            Console.Write("Enter new age (or press Enter to keep current): ");
            string? newAgeInput = Console.ReadLine();
            
            if (!string.IsNullOrWhiteSpace(newAgeInput))
            {
                if (int.TryParse(newAgeInput, out int newAge) && newAge >= 1 && newAge <= 120)
                {
                    student.Age = newAge;
                }
                else
                {
                    Console.WriteLine("Error: Invalid age. Age not updated.");
                }
            }

            Console.WriteLine($"\n✅ Student updated successfully!");
            Console.WriteLine($"Updated student: {student}");
        }

        private static void DeleteStudent()
        {
            Console.WriteLine("\n=== DELETE STUDENT ===");
            
            if (students.Count == 0)
            {
                Console.WriteLine("No students to delete.");
                return;
            }

            Console.Write("Enter student ID to delete: ");
            string? idInput = Console.ReadLine();
            
            if (!int.TryParse(idInput, out int id))
            {
                Console.WriteLine("Error: Please enter a valid ID.");
                return;
            }

            Student? student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                Console.WriteLine($"Error: Student with ID {id} not found.");
                return;
            }

            Console.WriteLine($"Student to delete: {student}");
            Console.Write("Are you sure you want to delete this student? (y/N): ");
            string? confirmation = Console.ReadLine();
            
            if (confirmation?.ToLower() == "y" || confirmation?.ToLower() == "yes")
            {
                students.Remove(student);
                Console.WriteLine($"\n✅ Student with ID {id} deleted successfully!");
            }
            else
            {
                Console.WriteLine("Deletion cancelled.");
            }
        }

        private static void AddSampleStudents()
        {
            students.Add(new Student(nextId++, "Emma Wilson", 8));
            students.Add(new Student(nextId++, "Liam Johnson", 9));
            students.Add(new Student(nextId++, "Sophia Brown", 7));
        }
    }
}