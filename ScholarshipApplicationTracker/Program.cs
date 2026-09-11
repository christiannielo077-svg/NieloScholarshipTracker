using System;

namespace ScholarshipTrackerSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to PUP Scholarship Application Tracker System");

            Console.Write("Enter your student number: ");
            string studentNumber = "2024-00654-BN-1"; 

            string userInput = Console.ReadLine();
            bool response = userInput == studentNumber;

            if (response)
            {
                Console.WriteLine("\nWelcome!");

               
                Console.WriteLine("Select Scholarship Program to Access:");
                Console.WriteLine("Type 1 - Academic Excellence Grant");
                Console.WriteLine("Type 2 - Student Assistance Program");
                Console.Write("Enter choice: ");
                int scholarshipType = Convert.ToInt16(Console.ReadLine());

                Console.WriteLine("\n--- MAIN  ---");
                Console.WriteLine("Type 1 - to view scholarship requirements");
                Console.WriteLine("Type 2 - to view my application status");
                Console.WriteLine("Type 3 - to exit");

                Console.Write("\nEnter your option: ");
                int choice = Convert.ToInt16(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("\n--- SCHOLARSHIP REQUIREMENTS ---");
                        if (scholarshipType == 1)
                        {
                            Console.WriteLine("Program: Academic Excellence Grant");
                            Console.WriteLine("Requirement: Minimum GPA of 1.50 with no failing grades.");
                        }
                        else if (scholarshipType == 2)
                        {
                            Console.WriteLine("Program: Student Assistance Program");
                            Console.WriteLine("RequirementS: Minimum GPA of 2.50 & Certificate of Indigency.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid Scholarship Program selected.");
                        }
                        break;

                    case 2:
                        Console.WriteLine("\n--- MY APPLICATION STATUS ---");
                        if (scholarshipType == 1)
                        {
                            Console.WriteLine("Scholarship: Academic Excellence Grant");
                            Console.WriteLine("Status: Approved");
                        }
                        else if (scholarshipType == 2)
                        {
                            Console.WriteLine("Scholarship: Student Assistance Program");
                            Console.WriteLine("Status: Under Review (Pending)");
                        }
                        else
                        {
                            Console.WriteLine("Invalid Scholarship Program selected.");
                        }
                        break;

                    case 3:
                        Console.WriteLine("\nThank you for using Scholarship Tracker System!");
                        break;

                    default:
                        Console.WriteLine("\nIncorrect input...");
                        break;
                }
            }
            else
            {
                Console.WriteLine("\nTry again. Invalid student number.");
            }
        }
    }
}