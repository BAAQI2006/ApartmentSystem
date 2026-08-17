using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApartmentSystem.Models
{
    public class Tenant : Person
    {
         public int TenantId { get; set; }
        public string Occupation { get; set; }
        public bool IsRentPaid { get; set; }

        public Tenant()
        {
        }

        public Tenant(int id, string fullName, string phoneNumber,int tenantId, string occupation)
            : base(id, fullName, phoneNumber)
        {
            TenantId = tenantId;
            Occupation = occupation;
            IsRentPaid = false;
        }

        public void PayRent()
        {
            IsRentPaid = true;
            Console.WriteLine($"{FullName} has paid rent.");
        }

        public override void DisplayDetails()
        {
            Console.WriteLine($"Name: {FullName}");
            Console.WriteLine($"Phone Number: {PhoneNumber}");
            Console.WriteLine($"Occupation: {Occupation}");
            Console.WriteLine($"Rent Paid: {IsRentPaid}");
        }
    }
}