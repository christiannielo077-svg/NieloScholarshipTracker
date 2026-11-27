using System;
using ScholarshipTrackerSystem.BusinessLogic;

namespace ScholarshipTrackerSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AuthenticationLogic authLogic = new AuthenticationLogic();
            ScholarshipRequirementLogic reqLogic = new ScholarshipRequirementLogic();
            ApplicationStatusLogic statusLogic = new ApplicationStatusLogic();

            Console.WriteLine("==================================================");
            Console.WriteLine("    PUP Scholarship Application Tracker System    ");
            Console.WriteLine("==================================================");

            Console.Write("Enter your student number (or type ADMIN): ");
            string userInput = (Console.ReadLine() ?? string.Empty).Trim().ToUpperInvariant();

            if (userInput == "ADMIN")
            {
                RunAdminMenu(statusLogic);
                return;
            }

            if (!authLogic.IsStudentNumberCorrect(userInput))
            {
                Console.WriteLine("\n[Authentication Failed] Invalid student number. Try again.");
                return;
            }

            Console.WriteLine("\n[Authentication Successful] Welcome!");

            bool appRunning = true;

            while (appRunning)
            {
                int scholarshipType = PromptScholarshipProgram();

                bool switchProgram = false;

                while (!switchProgram && appRunning)
                {
                    string programLabel = scholarshipType == 1
                        ? "Academic Excellence Grant"
                        : "Student Assistance Program";

                    Console.WriteLine($"\n---------------- MAIN MENU ({programLabel}) ----------------");
                    Console.WriteLine("[1] View scholarship requirements");
                    Console.WriteLine("[2] Apply / Update scholarship application");
                    Console.WriteLine("[3] Switch Scholarship Program");
                    Console.WriteLine("[4] View my application status & checklist");
                    Console.WriteLine("[5] Update requirement checklist");
                    Console.WriteLine("[6] Exit");
                    Console.WriteLine("------------------------------------------------------------");
                    Console.Write("Enter your option: ");

                    if (!int.TryParse(Console.ReadLine(), out int choice))
                    {
                        Console.WriteLine("\n[Error] Invalid input format. Please enter a number.");
                        continue;
                    }

                    switch (choice)
                    {
                        case 1:
                            Console.WriteLine("\n--- SCHOLARSHIP REQUIREMENTS ---");
                            Console.WriteLine(reqLogic.GetRequirements(scholarshipType));
                            break;

                        case 2:
                            HandleApplyOrUpdate(statusLogic, userInput, scholarshipType);
                            break;

                        case 3:
                            Console.WriteLine("\nSwitching scholarship program...");
                            switchProgram = true;
                            break;

                        case 4:
                            Console.WriteLine("\n--- MY APPLICATION STATUS ---");
                            Console.WriteLine(statusLogic.CheckStatus(userInput, scholarshipType));
                            break;

                        case 5:
                            HandleChecklistUpdate(statusLogic, userInput, scholarshipType);
                            break;

                        case 6:
                            Console.WriteLine("\nThank you for using PUP Scholarship Tracker System. Goodbye!");
                            appRunning = false;
                            break;

                        default:
                            Console.WriteLine("\n[Error] Invalid option! Please select between 1 and 6.");
                            break;
                    }
                }
            }
        }

        private static void RunAdminMenu(ApplicationStatusLogic statusLogic)
        {
            Console.WriteLine("\n[Admin Mode Activated]");
            bool adminRunning = true;

            while (adminRunning)
            {
                Console.WriteLine("\n---------------- ADMIN MENU ----------------");
                Console.WriteLine("[1] View all submitted applications");
                Console.WriteLine("[2] Approve / Reject an application");
                Console.WriteLine("[3] Exit");
                Console.WriteLine("--------------------------------------------");
                Console.Write("Enter your option: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("\n[Error] Please enter a valid number.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("\n" + statusLogic.GetAllApplicationsReport());
                        break;

                    case 2:
                        Console.Write("\nEnter Student Number to update (e.g., 2024-00001-BN-0): ");
                        string targetId = (Console.ReadLine() ?? string.Empty).Trim().ToUpperInvariant();

                        int progType = PromptScholarshipProgram();

                        Console.WriteLine("\nSelect New Status:");
                        Console.WriteLine("[1] Approved - Ready for Release");
                        Console.WriteLine("[2] Rejected - Incomplete / Not Qualified");
                        Console.WriteLine("[3] Under Final Review");
                        Console.Write("Enter choice (1-3): ");

                        string? statusChoice = Console.ReadLine()?.Trim();
                        string newStatus = statusChoice switch
                        {
                            "1" => "Approved - Ready for Release",
                            "2" => "Rejected - Incomplete / Not Qualified",
                            "3" => "Under Final Review",
                            _ => string.Empty
                        };

                        if (string.IsNullOrEmpty(newStatus))
                        {
                            Console.WriteLine("[Error] Invalid status choice.");
                        }
                        else
                        {
                            Console.WriteLine("\n" + statusLogic.UpdateApplicationStatusByAdmin(targetId, progType, newStatus));
                        }
                        break;

                    case 3:
                        Console.WriteLine("\nExiting Admin Mode. Goodbye!");
                        adminRunning = false;
                        break;

                    default:
                        Console.WriteLine("\n[Error] Please select between 1 and 3.");
                        break;
                }
            }
        }

        private static int PromptScholarshipProgram()
        {
            while (true)
            {
                Console.WriteLine("\nSelect Scholarship Program to Access:");
                Console.WriteLine("[1] Academic Excellence Grant");
                Console.WriteLine("[2] Student Assistance Program");
                Console.Write("Enter choice (1 or 2): ");

                if (int.TryParse(Console.ReadLine(), out int choice) && (choice == 1 || choice == 2))
                {
                    return choice;
                }

                Console.WriteLine("[Error] Invalid choice. Please enter 1 or 2.");
            }
        }

        private static void HandleApplyOrUpdate(
            ApplicationStatusLogic statusLogic,
            string studentNumber,
            int scholarshipType)
        {
            Console.WriteLine("\n--- APPLY / UPDATE APPLICATION ---");

            double gwa = ReadDouble("Enter your GWA (e.g., 1.50): ");
            double income = ReadDouble("Enter monthly family income in PHP (e.g., 15000): ");

            bool hasCor = ReadYesNo("Have you submitted COR? (y/n): ");
            bool hasGrades = ReadYesNo("Have you submitted Certified Copy of Grades? (y/n): ");
            bool hasIndigency = ReadYesNo("Have you submitted Indigency / Income Proof? (y/n): ");

            string result = statusLogic.SubmitOrUpdateApplication(
                studentNumber,
                scholarshipType,
                gwa,
                income,
                hasCor,
                hasGrades,
                hasIndigency);

            Console.WriteLine("\n" + result);
        }

        private static void HandleChecklistUpdate(
            ApplicationStatusLogic statusLogic,
            string studentNumber,
            int scholarshipType)
        {
            Console.WriteLine("\n" + statusLogic.GetChecklistView(studentNumber, scholarshipType));
            Console.Write("Enter item number to toggle (1-3, or 0 to cancel): ");

            if (int.TryParse(Console.ReadLine(), out int item) && item >= 1 && item <= 3)
            {
                Console.WriteLine("\n" + statusLogic.ToggleRequirement(studentNumber, scholarshipType, item));
            }
            else if (item != 0)
            {
                Console.WriteLine("[Error] Invalid item number.");
            }
        }

        private static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out double value) && value >= 0)
                {
                    return value;
                }
                Console.WriteLine("[Error] Please enter a valid non-negative number.");
            }
        }

        private static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();
                if (input == "y" || input == "yes") return true;
                if (input == "n" || input == "no") return false;
                Console.WriteLine("[Error] Please type 'y' or 'n'.");
            }
        }
    }
}