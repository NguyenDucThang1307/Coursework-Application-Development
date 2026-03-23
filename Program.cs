using System;
using System.Collections.Generic;
using System.Linq;

/* * PROJECT: Education Centre Desktop Information System
 * TASK: Task 3 - C# Console Application
 * DESCRIPTION: Management system for Teachers, Admins, and Students.
 * This version uses numerical selection for roles and the original UI layout.
 */

namespace EducationCentreSystem
{
    // ==========================================
    // BASE CLASS: Person (Encapsulation)
    // ==========================================
    // 'abstract' prevents the creation of a generic 'Person' object. 
    // It serves as a template for specific roles (Teacher, Admin, Student).
    public abstract class Person
    {
        public string Name { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
        public string Role { get; protected set; } // 'protected set' allows children to define the role while keeping it read-only for others.

        public Person(string name, string phone, string email, string role)
        {
            Name = name;
            Telephone = phone;
            Email = email;
            Role = role;
        }

        // 'abstract' method: Every class inheriting from Person MUST implement its own version of DisplayDetails.
        public abstract void DisplayDetails();
    }

    // ==========================================
    // DERIVED CLASSES (Inheritance)
    // ==========================================
    // Teacher inherits fields from Person and adds specific properties like Salary and Subjects.
    public class Teacher : Person
    {
        public double Salary { get; set; }
        public string Subject1 { get; set; }
        public string Subject2 { get; set; }

        // The ': base' keyword passes the common data (Name, Phone, Email) up to the parent Person constructor.
        public Teacher(string name, string phone, string email, double salary, string s1, string s2)
            : base(name, phone, email, "Teacher") { Salary = salary; Subject1 = s1; Subject2 = s2; }

        public override void DisplayDetails() =>
            Console.WriteLine($"[TEACHER] {Name} - Ph: {Telephone} - Email: {Email} - Salary: £{Salary} - Subjects: {Subject1}, {Subject2}");
    }

    public class Admin : Person
    {
        public double Salary { get; set; }
        public string WorkType { get; set; }
        public int WorkingHours { get; set; }

        public Admin(string name, string phone, string email, double salary, string type, int hours)
            : base(name, phone, email, "Admin") { Salary = salary; WorkType = type; WorkingHours = hours; }

        public override void DisplayDetails() =>
            Console.WriteLine($"[ADMIN] {Name} - Ph: {Telephone} - Email: {Email} - Salary: £{Salary} - Type: {WorkType} - Hours: {WorkingHours}");
    }

    public class Student : Person
    {
        public string[] Subjects { get; set; }

        public Student(string name, string phone, string email, string s1, string s2, string s3)
            : base(name, phone, email, "Student") { Subjects = new string[] { s1, s2, s3 }; }

        public override void DisplayDetails() =>
            Console.WriteLine($"[STUDENT] {Name} - Ph: {Telephone} - Email: {Email} - Subjects: {string.Join(", ", Subjects)}");
    }

    class Program
    {
        // Polymorphism: This single list can store Teacher, Admin, and Student objects because they are all types of 'Person'.
        private static List<Person> database = new List<Person>();

        static void Main(string[] args)
        {
            bool running = true;
            while (running) // Standard main loop to keep the application active until the user chooses to exit.
            {
                Console.WriteLine("\n--- Education Centre Information System ---");
                Console.WriteLine("1. Add New Data");
                Console.WriteLine("2. View All Data");
                Console.WriteLine("3. View by Role");
                Console.WriteLine("4. Edit Data");
                Console.WriteLine("5. Delete Data");
                Console.WriteLine("6. Exit");
                Console.Write("Choice: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": AddRecord(); break;
                    case "2": ViewAll(); break;
                    case "3": ViewByRole(); break;
                    case "4": EditRecord(); break;
                    case "5": DeleteRecord(); break;
                    case "6": running = false; break;
                }
            }
        }

        static void AddRecord()
        {
            Console.WriteLine("\nChoose Role (1.Teacher| 2.Admin | 3.Student): ");
            string choice = Console.ReadLine();
            Console.Write("Enter Name: "); string n = Console.ReadLine();
            Console.Write("Enter Telephone: "); string p = Console.ReadLine();
            Console.Write("Enter Email: "); string e = Console.ReadLine();

            // Branching logic determines which specific class to instantiate based on user input.
            if (choice == "1")
            {
                Console.Write("Salary: "); double s = double.Parse(Console.ReadLine());
                Console.Write("Subject 1: "); string s1 = Console.ReadLine();
                Console.Write("Subject 2: "); string s2 = Console.ReadLine();
                database.Add(new Teacher(n, p, e, s, s1, s2));
            }
            else if (choice == "2")
            {
                Console.Write("Salary: "); double s = double.Parse(Console.ReadLine());
                Console.Write("Work Type: "); string t = Console.ReadLine();
                Console.Write("Working Hours: "); int h = int.Parse(Console.ReadLine());
                database.Add(new Admin(n, p, e, s, t, h));
            }
            else if (choice == "3")
            {
                Console.Write("Subject 1: "); string s1 = Console.ReadLine();
                Console.Write("Subject 2: "); string s2 = Console.ReadLine();
                Console.Write("Subject 3: "); string s3 = Console.ReadLine();
                database.Add(new Student(n, p, e, s1, s2, s3));
            }
        }

        static void ViewAll() => database.ForEach(p => p.DisplayDetails());

        static void ViewByRole()
        {
            Console.WriteLine("\nSelect Role to View (1.Teacher| 2.Admin | 3.Student): ");
            string choice = Console.ReadLine();
            string roleToFind = "";

            if (choice == "1") roleToFind = "Teacher";
            else if (choice == "2") roleToFind = "Admin";
            else if (choice == "3") roleToFind = "Student";
            else { Console.WriteLine("Invalid selection."); return; }

            // LINQ 'Where' clause efficiently filters the database for objects with the matching Role string.
            var filtered = database.Where(p => p.Role == roleToFind).ToList();
            if (filtered.Count == 0) Console.WriteLine($"No {roleToFind} records found.");
            else filtered.ForEach(p => p.DisplayDetails());
        }

        static void EditRecord()
        {
            Console.Write("Enter Name of record to edit: ");
            string searchName = Console.ReadLine();
            // OrdinalIgnoreCase ensures the search is not case-sensitive (e.g., 'john' finds 'John').
            var matches = database.Where(p => p.Name.Equals(searchName, StringComparison.OrdinalIgnoreCase)).ToList();

            if (matches.Count == 0) { Console.WriteLine("Not found."); return; }

            Person target = matches[0];
            // If multiple people share the same name, this section allows the user to select the correct index.
            if (matches.Count > 1)
            {
                Console.WriteLine("Multiple records found. Choose one:");
                for (int i = 0; i < matches.Count; i++) { Console.Write($"{i + 1}. "); matches[i].DisplayDetails(); }
                int c = int.Parse(Console.ReadLine());
                target = matches[c - 1];
            }

            // Update logic: checking !string.IsNullOrEmpty allows the user to press 'Enter' to keep the current value.
            Console.Write($"New Name [{target.Name}]: "); string n = Console.ReadLine();
            if (!string.IsNullOrEmpty(n)) target.Name = n;
            Console.Write($"New Phone [{target.Telephone}]: "); string ph = Console.ReadLine();
            if (!string.IsNullOrEmpty(ph)) target.Telephone = ph;
            Console.Write($"New Email [{target.Email}]: "); string em = Console.ReadLine();
            if (!string.IsNullOrEmpty(em)) target.Email = em;

            // Pattern Matching: These blocks identify the actual type of 'target' to access unique fields (like Salary).
            if (target is Teacher t)
            {
                Console.Write($"New Salary [{t.Salary}]: "); string sIn = Console.ReadLine();
                if (!string.IsNullOrEmpty(sIn)) t.Salary = double.Parse(sIn);
                Console.Write($"New Sub1 [{t.Subject1}]: "); string s1 = Console.ReadLine();
                if (!string.IsNullOrEmpty(s1)) t.Subject1 = s1;
                Console.Write($"New Sub2 [{t.Subject2}]: "); string s2 = Console.ReadLine();
                if (!string.IsNullOrEmpty(s2)) t.Subject2 = s2;
            }
            else if (target is Admin a)
            {
                Console.Write($"New Salary [{a.Salary}]: "); string sIn = Console.ReadLine();
                if (!string.IsNullOrEmpty(sIn)) a.Salary = double.Parse(sIn);
                Console.Write($"New Work Type [{a.WorkType}]: "); string ty = Console.ReadLine();
                if (!string.IsNullOrEmpty(ty)) a.WorkType = ty;
                Console.Write($"New Hours [{a.WorkingHours}]: "); string hIn = Console.ReadLine();
                if (!string.IsNullOrEmpty(hIn)) a.WorkingHours = int.Parse(hIn);
            }
            else if (target is Student s)
            {
                for (int i = 0; i < 3; i++)
                {
                    Console.Write($"New Sub{i + 1} [{s.Subjects[i]}]: ");
                    string sub = Console.ReadLine(); if (!string.IsNullOrEmpty(sub)) s.Subjects[i] = sub;
                }
            }
            Console.WriteLine("Updated.");
        }

        static void DeleteRecord()
        {
            Console.Write("Enter Name to delete: ");
            string searchName = Console.ReadLine();
            var matches = database.Where(p => p.Name.Equals(searchName, StringComparison.OrdinalIgnoreCase)).ToList();

            if (matches.Count == 0) { Console.WriteLine("Not found."); return; }

            Person target = matches[0];
            if (matches.Count > 1)
            {
                Console.WriteLine("Multiple found. Choose one to delete:");
                for (int i = 0; i < matches.Count; i++) { Console.Write($"{i + 1}. "); matches[i].DisplayDetails(); }
                int c = int.Parse(Console.ReadLine());
                target = matches[c - 1];
            }
            // Remove() identifies the specific object reference in the list and deletes it.
            database.Remove(target);
            Console.WriteLine("Deleted.");
        }
    }
}
