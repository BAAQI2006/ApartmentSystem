using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApartmentSystem.Models
{
    public class ApartmentManager
    {
         public string ManagerName { get; set; }
        public List<Apartment> Apartments { get; set; }

        public ApartmentManager(string managerName)
        {
            ManagerName = managerName;
            Apartments = new List<Apartment>();
        }

        public void AddApartment(Apartment apartment)
        {
            Apartments.Add(apartment);
        }

        public void DisplayAllApartments()
        {
            foreach (Apartment apartment in Apartments)
            {
                apartment.DisplayApartment();
            }
        }

        public void DisplayVacantApartments()
        {
            foreach (Apartment apartment in Apartments)
            {
                if (!apartment.IsOccupied)
                {
                    apartment.DisplayApartment();
                }
            }
        }

        public void DisplayOccupiedApartments()
        {
            foreach (Apartment apartment in Apartments)
            {
                if (apartment.IsOccupied)
                {
                    apartment.DisplayApartment();
                }
            }
        }

        public decimal CalculateMonthlyRevenue()
        {
            decimal total = 0;

            foreach (Apartment apartment in Apartments)
            {
                total += apartment.MonthlyRent;
            }

            return total;
        }

        public Apartment FindApartment(string apartmentNumber)
        {
            foreach (Apartment apartment in Apartments)
            {
                if (apartment.ApartmentNumber == apartmentNumber)
                {
                    return apartment;
                }
            }

            return null;
        }
    }
}