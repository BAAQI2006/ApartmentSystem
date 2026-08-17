using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MySqlConnector;
using ApartmentSystem.Models;

namespace ApartmentSystem.Repositories
{
    public class TenantRepository 
    {
        private const string connectionString ="server=localhost;database=apartment_system;uid=root;password=123456;";

        private MySqlConnection connection;

        public TenantRepository()
        {
            connection = new MySqlConnection(connectionString);
            connection.Open();

            Console.WriteLine("connection to the database established successfully.");
        }

        public void AddTenant(Tenant tenant)
        {
            using var connection = new MySqlConnection(connectionString);
            connection.Open();

            string personQuery = @"INSERT INTO person (person_id, full_name, phone_number)                           
            VALUES(@person_id, @full_name, @phone_number)";

            using var personCommand = new MySqlCommand(personQuery, connection);

            personCommand.Parameters.AddWithValue("@person_id", tenant.Id);
            personCommand.Parameters.AddWithValue("@full_name", tenant.FullName);
            personCommand.Parameters.AddWithValue("@phone_number", tenant.PhoneNumber);

            personCommand.ExecuteNonQuery();


            string tenantQuery = @"INSERT INTO tenant (tenant_id, person_id, occupation, is_rent_paid)
            VALUES(@tenant_id, @person_id, @occupation, @is_rent_paid)";
            using var tenantCommand = new MySqlCommand(tenantQuery, connection);

            tenantCommand.Parameters.AddWithValue("@tenant_id", tenant.TenantId);
            tenantCommand.Parameters.AddWithValue("@person_id", tenant.Id);
            tenantCommand.Parameters.AddWithValue("@occupation", tenant.Occupation);
            tenantCommand.Parameters.AddWithValue("@is_rent_paid", tenant.IsRentPaid);

            tenantCommand.ExecuteNonQuery();
        }

        public void DeleteTenant(int tenantId)
        {
            using var connection = new MySqlConnection(connectionString);
            connection.Open();

            string getPersonQuery = @"SELECT person_id FROM tenant WHERE tenant_id = @tenant_id";

            using var getPersonCommand = new MySqlCommand(getPersonQuery, connection);
            getPersonCommand.Parameters.AddWithValue("@tenant_id", tenantId);

            int personId = Convert.ToInt32(getPersonCommand.ExecuteScalar());

            string tenantQuery = @"DELETE FROM tenant WHERE tenant_id = @tenant_id";
            using var tenantCommand = new MySqlCommand(tenantQuery, connection);
            tenantCommand.Parameters.AddWithValue("@tenant_id", tenantId);

            tenantCommand.ExecuteNonQuery();
            string personQuery = @"DELETE FROM person WHERE person_id = @person_id";
            using var personCommand = new MySqlCommand(personQuery, connection);
            personCommand.Parameters.AddWithValue("@person_id", personId);

            personCommand.ExecuteNonQuery();
        }

            public List<Tenant> GetAllTenants()
        {
            List<Tenant> tenants = new List<Tenant>();

            using var connection = new MySqlConnection(connectionString);
            connection.Open();

            string query = @"SELECT t.tenant_id, t.person_id, t.occupation, t.is_rent_paid, p.full_name, p.phone_number FROM tenant t
            INNER JOIN person p ON t.person_id = p.person_id";

            using var command = new MySqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                tenants.Add(new Tenant
                {
                    Id = reader.GetInt32("person_id"),
                    FullName = reader.GetString("full_name"),
                    PhoneNumber = reader.GetString("phone_number"),
                    TenantId = reader.GetInt32("tenant_id"),
                    Occupation = reader.GetString("occupation"),
                    IsRentPaid = reader.GetBoolean("is_rent_paid")
                });
            }

            return tenants;
        }

            public Tenant GetTenant(int tenantId)
        {
            using var connection = new MySqlConnection(connectionString);
            connection.Open();

            string query = @"select t.tenant_id,t.person_id, t.occupation, p.full_name, p.phone_number
            FROM tenant t INNER JOIN person p ON t.person_id = p.person_id WHERE t.tenant_id = @tenant_id";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@tenant_id", tenantId);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Tenant
                {
                    Id = reader.GetInt32("person_id"),
                    FullName = reader.GetString("full_name"),
                    PhoneNumber = reader.GetString("phone_number"),
                    TenantId = reader.GetInt32("tenant_id"),
                    Occupation = reader.GetString("occupation"),
                    IsRentPaid = reader.GetBoolean("is_rent_paid")
                };
            }

            return null;
        }

public void UpdateTenant(Tenant tenant)
{
    using var connection = new MySqlConnection(connectionString);
    connection.Open();

    string personQuery = @"UPDATE person
    SET full_name = @full_name, phone_number = @phone_number
    WHERE person_id = @person_id";

    using var personCommand = new MySqlCommand(personQuery, connection);

    personCommand.Parameters.AddWithValue("@full_name", tenant.FullName);
    personCommand.Parameters.AddWithValue("@phone_number", tenant.PhoneNumber);
    personCommand.Parameters.AddWithValue("@person_id", tenant.Id);

    personCommand.ExecuteNonQuery();


    string tenantQuery = @"UPDATE tenant
    SET occupation = @occupation,remain delete
    is_rent_paid = @is_rent_paid
    WHERE tenant_id = @tenant_id";

    using var tenantCommand = new MySqlCommand(tenantQuery, connection);

    tenantCommand.Parameters.AddWithValue("@occupation", tenant.Occupation);
    tenantCommand.Parameters.AddWithValue("@is_rent_paid", tenant.IsRentPaid);
    tenantCommand.Parameters.AddWithValue("@tenant_id", tenant.TenantId);

    tenantCommand.ExecuteNonQuery();
}
  }
}
