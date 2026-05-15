

using Student_Management_System;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Security.Cryptography;

internal class Program
{
    private static void Main(string[] args)
    {

        Student[] students = new Student[20];
            int count = 0;
            int nextId = 1;
            while (true)
            {
                
                Console.WriteLine("Student Management System");
                Console.WriteLine("1/ Add Student");
                Console.WriteLine("2/Display All Students");
                Console.WriteLine("3/Search by Name");
                Console.WriteLine("4/Search by ID");
                Console.WriteLine("5/Delete Student by ID");
                Console.WriteLine("6/Count Passed & Failed");
                Console.WriteLine("7/Get Highest Grade");
                Console.WriteLine("8/Exit");

                Console.Write("Enter your choice: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        // Add Student
                        if (count >= students.Length)
                        {
                            Console.WriteLine("Array is full");
                            break;
                        }

                        Console.Write("Enter Name ");
                        string name = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(name))
                        {
                            Console.WriteLine("Name cannot be empty");
                            break;
                        }

                        Console.Write("Enter Age: ");
                        int age = Convert.ToInt32(Console.ReadLine());

                        if (age < 6 || age > 30)
                        {
                            Console.WriteLine("Age must be between 6 and 30");
                            break;
                        }

                        Console.Write("Enter Grade: ");
                        double grade = Convert.ToDouble(Console.ReadLine());

                        if (grade < 0 || grade > 100)
                        {
                            Console.WriteLine("Grade must be between 0 and 100");
                            break;
                        }

                        Student s = new Student();
                        s.Id = nextId++;
                        s.Name = name;
                        s.Age = age;
                        s.Grade = grade;
                       students[count] = s;
                        count++;
                       Console.WriteLine("Student added successfully");
                        break;

                    case 2:
                        // Display All Students

                        if (count == 0)
                        {
                            Console.WriteLine("No students found");
                        }
                        else
                        {
                            Console.WriteLine("Student  found");

                            for (int i = 0; i < count; i++)
                            {
                                Console.WriteLine("ID= " + students[i].Id);
                                Console.WriteLine("Name= " + students[i].Name);
                                Console.WriteLine("Age= " + students[i].Age);
                                Console.WriteLine("Grade=" + students[i].Grade);
                               
                            }
                        }

                        break;

                    case 3:
                        // Search by Name

                        Console.Write("Enter student name ");
                        string searchName = Console.ReadLine();
                        bool foundName = false;

                        for (int i = 0; i < count; i++)
                        {
                            if (students[i].Name.ToLower() == searchName.ToLower())
                            {
                                Console.WriteLine("ID= " + students[i].Id);
                                Console.WriteLine("Name= " + students[i].Name);
                                Console.WriteLine("Age= " + students[i].Age);
                                Console.WriteLine("Grade= " + students[i].Grade);

                                foundName = true;
                            }
                        }

                        if (!foundName)
                        {
                            Console.WriteLine("Student not found");
                        }

                        break;

                    case 4:
                        // Search by ID

                        Console.Write("Enter ID ");
                        int searchId = Convert.ToInt32(Console.ReadLine());

                        bool foundId = false;

                        for (int i = 0; i < count; i++)
                        {
                            if (students[i].Id == searchId)
                            {
                                Console.WriteLine("ID= " + students[i].Id);
                                Console.WriteLine("Name= " + students[i].Name);
                                Console.WriteLine("Age= " + students[i].Age);
                                Console.WriteLine("Grade= " + students[i].Grade);

                                foundId = true;
                            }
                        }

                        if (!foundId)
                        {
                            Console.WriteLine("Student not found");
                        }

                        break;

                    case 5:
                        // Delete Student

                        Console.Write("Enter ID to delete: ");
                        int deleteId = Convert.ToInt32(Console.ReadLine());

                        bool deleted = false;

                        for (int i = 0; i < count; i++)
                        {
                            if (students[i].Id == deleteId)
                            {
                                // Shift elements
                                for (int j = i; j < count - 1; j++)
                                {
                                    students[j] = students[j + 1];
                                }

                                students[count - 1] = null;
                                count--;

                                deleted = true;

                                Console.WriteLine("Deleted successfully");
                                break;
                            }
                        }

                        if (!deleted)
                        {
                            Console.WriteLine("Student not found");
                        }

                        break;

                    case 6:
                        // Count Passed & Failed

                        int passed = 0;
                        int failed = 0;

                        for (int i = 0; i < count; i++)
                        {
                            if (students[i].Grade >= 50)
                            {
                                passed++;
                            }
                            else
                            {
                                failed++;
                            }
                        }

                        Console.WriteLine("Passed Students: " + passed);
                        Console.WriteLine("Failed Students: " + failed);

                        break;

                    case 7:
                        // Highest Grade

                        if (count == 0)
                        {
                            Console.WriteLine("No students found");
                        }
                        else
                        {
                            Student topStudent = students[0];

                            for (int i = 1; i < count; i++)
                            {
                                if (students[i].Grade > topStudent.Grade)
                                {
                                    topStudent = students[i];
                                }
                            }

                            Console.WriteLine("Top Student= " + topStudent.Name);
                            Console.WriteLine("Highest Grade=" + topStudent.Grade);
                        }

                        break;

                    case 8:
                        // Exit

                        Console.WriteLine("Program Ended");
                        return;

                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
        }
    }
