using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApartmentSystem.Models;
using ApartmentSystem.Services;

namespace ApartmentSystem.Menu
{
    public class TenantMenu
    {
          private readonly TenantService tenantService;

        public TenantMenu()
        {
            tenantService = new TenantService();
        }

        public void ShowMenu()
        {
            int choice;

            do
            {
                Console.WriteLine("\n===== TENANT MENU =====");
                Console.WriteLine("1. Add Tenant");
                Console.WriteLine("2. View Tenant");
                Console.WriteLine("3. View All Tenants");
                Console.WriteLine("4. Update Tenant");
                Console.WriteLine("5. Delete Tenant");
                Console.WriteLine("6. Exit");

                Console.Write("Enter your choice: ");
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddTenant();
                        break;

                    case 2:
                        GetTenant();
                        break;

                    case 3:
                        GetAllTenants();
                        break;

                    case 4:
                        UpdateTenant();
                        break;

                    case 5:
                        DeleteTenant();
                        break;

                    case 6:
                        Console.WriteLine("Exiting Tenant Menu...");
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }

            } while (choice != 6);
        }

        private void AddTenant()
        {
            Console.Write("Enter Person ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Full Name: ");
            string fullName = Console.ReadLine();

            Console.Write("Enter Phone Number: ");
            string phoneNumber = Console.ReadLine();

            Console.Write("Enter Tenant ID: ");
            int tenantId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Occupation: ");
            string occupation = Console.ReadLine();

            Tenant tenant = new Tenant(
                id,
                fullName,
                phoneNumber,
                tenantId,
                occupation
            );

            tenantService.AddTenant(tenant);

            Console.WriteLine("Tenant added successfully!");
        }

        private void GetTenant()
        {
            Console.Write("Enter Tenant ID: ");
            int tenantId = Convert.ToInt32(Console.ReadLine());

            Tenant tenant = tenantService.GetTenant(tenantId);

            if (tenant == null)
            {
                Console.WriteLine("Tenant not found.");
                return;
            }

            Console.WriteLine("\n===== TENANT =====");
            Console.WriteLine($"Tenant ID: {tenant.TenantId}");
            Console.WriteLine($"Name: {tenant.FullName}");
            Console.WriteLine($"Phone: {tenant.PhoneNumber}");
            Console.WriteLine($"Occupation: {tenant.Occupation}");
            Console.WriteLine($"Rent Paid: {tenant.IsRentPaid}");
        }

        private void GetAllTenants()
        {
            var tenants = tenantService.GetAllTenants();

            if (tenants.Count == 0)
            {
                Console.WriteLine("No tenants found.");
                return;
            }

            Console.WriteLine("\n===== ALL TENANTS =====");

            foreach (var tenant in tenants)
            {
                Console.WriteLine($"Tenant ID: {tenant.TenantId}");
                Console.WriteLine($"Name: {tenant.FullName}");
                Console.WriteLine($"Phone: {tenant.PhoneNumber}");
                Console.WriteLine($"Occupation: {tenant.Occupation}");
                Console.WriteLine($"Rent Paid: {tenant.IsRentPaid}");
                Console.WriteLine("-----------------------");
            }
        }

        private void UpdateTenant()
        {
            Console.Write("Enter Tenant ID: ");
            int tenantId = Convert.ToInt32(Console.ReadLine());

            Tenant tenant = tenantService.GetTenant(tenantId);

            if (tenant == null)
            {
                Console.WriteLine("Tenant not found.");
                return;
            }

            Console.Write("Enter new Full Name: ");
            tenant.FullName = Console.ReadLine();

            Console.Write("Enter new Phone Number: ");
            tenant.PhoneNumber = Console.ReadLine();

            Console.Write("Enter new Occupation: ");
            tenant.Occupation = Console.ReadLine();

            tenantService.UpdateTenant(tenant);

            Console.WriteLine("Tenant updated successfully!");
        }

        private void DeleteTenant()
        {
            Console.Write("Enter Tenant ID: ");
            int tenantId = Convert.ToInt32(Console.ReadLine());

            Tenant tenant = tenantService.GetTenant(tenantId);

            if (tenant == null)
            {
                Console.WriteLine("Tenant not found.");
                return;
            }

            tenantService.DeleteTenant(tenantId);

            Console.WriteLine("Tenant deleted successfully!");
        }
    }
}