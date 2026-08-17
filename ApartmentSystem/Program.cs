using System;
using ApartmentSystem.Menu;

namespace ApartmentSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            TenantMenu tenantMenu = new TenantMenu();
            ApartmentMenu apartmentMenu = new ApartmentMenu();

            int choice;

            do
            {
                Console.WriteLine("\n===== APARTMENT MANAGEMENT SYSTEM =====");
                Console.WriteLine("1. Tenant");
                Console.WriteLine("2. Apartment");
                Console.WriteLine("3. Exit");

                Console.Write("Enter your choice: ");
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        tenantMenu.ShowMenu();
                        break;

                    case 2:
                        apartmentMenu.ShowMenu();
                        break;

                    case 3:
                        Console.WriteLine("Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }

            } while (choice != 3);
        }
    }
}
