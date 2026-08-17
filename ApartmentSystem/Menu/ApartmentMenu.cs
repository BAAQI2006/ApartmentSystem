using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApartmentSystem.Models;
using ApartmentSystem.Services;

namespace ApartmentSystem.Menu
{
    public class ApartmentMenu
    {
        private readonly ApartmentService apartmentService;

        public ApartmentMenu()
        {
            apartmentService = new ApartmentService();
        }

        public void ShowMenu()
        {
            int choice;

            do
            {
                Console.WriteLine("\n===== APARTMENT MENU =====");
                Console.WriteLine("1. Add Apartment");
                Console.WriteLine("2. View Apartment");
                Console.WriteLine("3. View All Apartments");
                Console.WriteLine("4. Update Apartment");
                Console.WriteLine("5. Delete Apartment");
                Console.WriteLine("6. Exit");

                Console.Write("Enter your choice: ");
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddApartment();
                        break;

                    case 2:
                        GetApartment();
                        break;

                    case 3:
                        GetAllApartments();
                        break;

                    case 4:
                        UpdateApartment();
                        break;

                    case 5:
                        DeleteApartment();
                        break;

                    case 6:
                        Console.WriteLine("Exiting Apartment Menu...");
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }

            } while (choice != 6);
        }

        private void AddApartment()
        {
            Console.Write("Enter Apartment Number: ");
            string apartmentNumber = Console.ReadLine();

            Console.Write("Enter Number of Rooms: ");
            int numberOfRooms = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Monthly Rent: ");
            decimal monthlyRent = Convert.ToDecimal(Console.ReadLine());

            Apartment apartment = new Apartment(
                apartmentNumber,
                numberOfRooms,
                monthlyRent
            );

            apartmentService.AddApartment(apartment);

            Console.WriteLine("Apartment added successfully!");
        }

        private void GetApartment()
        {
            Console.Write("Enter Apartment Number: ");
            string apartmentNumber = Console.ReadLine();

            Apartment apartment = apartmentService.GetApartment(apartmentNumber);

            if (apartment == null)
            {
                Console.WriteLine("Apartment not found.");
                return;
            }

            Console.WriteLine("\n===== APARTMENT =====");
            Console.WriteLine($"Apartment Number: {apartment.ApartmentNumber}");
            Console.WriteLine($"Number of Rooms: {apartment.NumberOfRooms}");
            Console.WriteLine($"Monthly Rent: ₦{apartment.MonthlyRent}");
            Console.WriteLine($"Occupied: {apartment.IsOccupied}");
        }

        private void GetAllApartments()
        {
            var apartments = apartmentService.GetAllApartments();

            if (apartments.Count == 0)
            {
                Console.WriteLine("No apartments found.");
                return;
            }

            Console.WriteLine("\n===== ALL APARTMENTS =====");

            foreach (var apartment in apartments)
            {
                Console.WriteLine($"Apartment Number: {apartment.ApartmentNumber}");
                Console.WriteLine($"Number of Rooms: {apartment.NumberOfRooms}");
                Console.WriteLine($"Monthly Rent: ₦{apartment.MonthlyRent}");
                Console.WriteLine($"Occupied: {apartment.IsOccupied}");
                Console.WriteLine("-------------------------");
            }
        }

        private void UpdateApartment()
        {
            Console.Write("Enter Apartment Number: ");
            string apartmentNumber = Console.ReadLine();

            Apartment apartment = apartmentService.GetApartment(apartmentNumber);

            if (apartment == null)
            {
                Console.WriteLine("Apartment not found.");
                return;
            }

            Console.Write("Enter new Number of Rooms: ");
            apartment.NumberOfRooms = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter new Monthly Rent: ");
            apartment.MonthlyRent = Convert.ToDecimal(Console.ReadLine());

            apartmentService.UpdateApartment(apartment);

            Console.WriteLine("Apartment updated successfully!");
        }

        private void DeleteApartment()
        {
            Console.Write("Enter Apartment Number: ");
            string apartmentNumber = Console.ReadLine();

            Apartment apartment = apartmentService.GetApartment(apartmentNumber);

            if (apartment == null)
            {
                Console.WriteLine("Apartment not found.");
                return;
            }

            apartmentService.DeleteApartment(apartmentNumber);

            Console.WriteLine("Apartment deleted successfully!");
        }
    }
}