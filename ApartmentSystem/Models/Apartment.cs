using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApartmentSystem.Models;

namespace ApartmentSystem.Models
{
    public class Apartment
    {
         public string ApartmentNumber { get; set; }
        public int NumberOfRooms { get; set; }
        public decimal MonthlyRent { get; set; }
        public bool IsOccupied { get; set; }
        public Tenant Tenant { get; set; }

        public Apartment()
        {
        }

        public Apartment(string apartmentNumber, int numberOfRooms, decimal monthlyRent)
        {
            ApartmentNumber = apartmentNumber;
            NumberOfRooms = numberOfRooms;
            MonthlyRent = monthlyRent;
            IsOccupied = false;
            Tenant = null;
        }

        public void AssignTenant(Tenant tenant)
        {
            if (IsOccupied)
            {
                Console.WriteLine("Apartment is already occupied.");
            }
            else
            {
                Tenant = tenant;
                IsOccupied = true;
                Console.WriteLine($"{tenant.FullName} assigned to Apartment {ApartmentNumber}.");
            }
        }

        public void RemoveTenant()
        {
            if (!IsOccupied)
            {
                Console.WriteLine("Apartment is already vacant.");
            }
            else
            {
                Console.WriteLine($"{Tenant.FullName} removed from Apartment {ApartmentNumber}.");
                Tenant = null;
                IsOccupied = false;
            }
        }

       public void RecordRentPayment()
        {
            if (Tenant != null)
            {
                Tenant.PayRent();
            }
            else
            {
                Console.WriteLine("No tenant in this apartment.");
            }
        }
        public void DisplayApartment()
        {
            Console.WriteLine($"\nApartment Number: {ApartmentNumber}");
            Console.WriteLine($"Number of Rooms: {NumberOfRooms}");
            Console.WriteLine($"Monthly Rent: ₦{MonthlyRent}");
            Console.WriteLine($"Occupied: {IsOccupied}");

            if (IsOccupied)
            {
                Console.WriteLine($"Tenant: {Tenant.FullName}");
            }
            else
            {
                Console.WriteLine("Tenant: None");
            }
        }
    }
}