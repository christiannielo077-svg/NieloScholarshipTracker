using System;
using ScholarshipTrackerSystem.BusinessLogic;

namespace ScholarshipTrackerSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Pag-instantiate ng ating mga hiwalay na business logic classes
            AuthenticationLogic authLogic = new AuthenticationLogic();
            ScholarshipRequirementLogic reqLogic = new ScholarshipRequirementLogic();
            ApplicationStatusLogic statusLogic = new ApplicationStatusLogic();

            Console.WriteLine("==================================================");
            Console.WriteLine("    PUP Scholarship Application Tracker System    ");
            Console.WriteLine("==================================================");

            Console.Write("Enter your student number: ");
            string userInput = Console.ReadLine();

            // 1. Authentication Check
            if (authLogic.IsStudentNumberCorrect(userInput))
            {
                Console.WriteLine("\n[Authentication Successful] Welcome!");

                Console.WriteLine("\nSelect Scholarship Program to Access:");
                Console.WriteLine("[1] Academic Excellence Grant");
                Console.WriteLine("[2] Student Assistance Program");
                Console.Write("Enter choice (1 or 2): ");

                if (int.TryParse(Console.ReadLine(), out int scholarshipType) && (scholarshipType == 1 || scholarshipType == 2))
                {
                    bool exitRequested = false;

                    // Main Menu Loop
                    while (!exitRequested)
                    {
                        Console.WriteLine("\n---------------- MAIN MENU ----------------");
                        Console.WriteLine("[1] View scholarship requirements");
                        Console.WriteLine("[2] View my application status");
                        Console.WriteLine("[3] Exit");
                        Console.WriteLine("-------------------------------------------");

                        Console.Write("Enter your option: ");

                        if (int.TryParse(Console.ReadLine(), out int choice))
                        {
                            switch (choice)
                            {
                                case 1:
                                    Console.WriteLine("\n--- SCHOLARSHIP REQUIREMENTS ---");
                                    Console.WriteLine(reqLogic.GetRequirements(scholarshipType));
                                    break;

                                case 2:
                                    Console.WriteLine("\n--- MY APPLICATION STATUS ---");
                                    Console.WriteLine(statusLogic.CheckStatus(scholarshipType));
                                    break;

                                case 3:
                                    Console.WriteLine("\nThank you for using PUP Scholarship Tracker System. Goodbye!");
                                    exitRequested = true;
                                    break;

                                default:
                                    Console.WriteLine("\n[Error] Invalid option! Please select between 1 and 3.");
                                    break;
                            }
                        }
                        else
                        {
                            Console.WriteLine("\n[Error] Invalid input format. Please enter a valid number.");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("\n[Error] Invalid Scholarship Program selected.");
                }
            }
            else
            {
                Console.WriteLine("\n[Authentication Failed] Invalid student number. Try again.");
            }
        }
    }
}