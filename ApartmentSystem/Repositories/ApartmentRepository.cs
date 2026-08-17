using System;
using System.Collections.Generic;
using MySqlConnector;
using ApartmentSystem.Models;

namespace ApartmentSystem.Repositories
{
    public class ApartmentRepository
    {
        private const string connectionString =
            "server=localhost;database=apartment_system;uid=root;password=123456;";

        public ApartmentRepository()
        {
            Console.WriteLine("connection to the database established successfully.");
        }

        public void AddApartment(Apartment apartment)
        {
            using var connection = new MySqlConnection(connectionString);
            connection.Open();

            string query = @"INSERT INTO apartment
            (apartment_number, number_of_rooms, monthly_rent, is_occupied, tenant_id)
            VALUES
            (@apartment_number, @number_of_rooms, @monthly_rent, @is_occupied, @tenant_id)";

            using var command = new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@apartment_number", apartment.ApartmentNumber);
            command.Parameters.AddWithValue("@number_of_rooms", apartment.NumberOfRooms);
            command.Parameters.AddWithValue("@monthly_rent", apartment.MonthlyRent);
            command.Parameters.AddWithValue("@is_occupied", apartment.IsOccupied);

            command.Parameters.AddWithValue("@tenant_id",
                apartment.Tenant == null
                ? DBNull.Value
                : apartment.Tenant.TenantId);

            command.ExecuteNonQuery();
        }

        public Apartment GetApartment(string apartmentNumber)
        {
            using var connection = new MySqlConnection(connectionString);
            connection.Open();

            string query = @"SELECT apartment_number, number_of_rooms, monthly_rent, is_occupied, tenant_id FROM apartment
            WHERE apartment_number = @apartment_number";

            using var command = new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@apartment_number", apartmentNumber);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Apartment
                {
                    ApartmentNumber = reader.GetString("apartment_number"),
                    NumberOfRooms = reader.GetInt32("number_of_rooms"),
                    MonthlyRent = reader.GetDecimal("monthly_rent"),
                    IsOccupied = reader.GetBoolean("is_occupied")
                };
            }

            return null;
        }

        public List<Apartment> GetAllApartments()
        {
            List<Apartment> apartments = new List<Apartment>();

            using var connection = new MySqlConnection(connectionString);
            connection.Open();

            string query = @"SELECT apartment_number, number_of_rooms, monthly_rent, is_occupied, tenant_id FROM apartment";

            using var command = new MySqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                apartments.Add(new Apartment
                {
                    ApartmentNumber = reader.GetString("apartment_number"),
                    NumberOfRooms = reader.GetInt32("number_of_rooms"),
                    MonthlyRent = reader.GetDecimal("monthly_rent"),
                    IsOccupied = reader.GetBoolean("is_occupied")
                });
            }

            return apartments;
        }

        public void UpdateApartment(Apartment apartment)
        {
            using var connection = new MySqlConnection(connectionString);
            connection.Open();

            string query = @"UPDATE apartment
            SET number_of_rooms = @number_of_rooms,
                monthly_rent = @monthly_rent,
                is_occupied = @is_occupied,
                tenant_id = @tenant_id
            WHERE apartment_number = @apartment_number";

            using var command = new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@number_of_rooms", apartment.NumberOfRooms);
            command.Parameters.AddWithValue("@monthly_rent", apartment.MonthlyRent);
            command.Parameters.AddWithValue("@is_occupied", apartment.IsOccupied);

            command.Parameters.AddWithValue("@tenant_id",
                apartment.Tenant == null
                ? DBNull.Value
                : apartment.Tenant.TenantId);

            command.Parameters.AddWithValue("@apartment_number", apartment.ApartmentNumber);

            command.ExecuteNonQuery();
        }

        public void DeleteApartment(string apartmentNumber)
        {
            using var connection = new MySqlConnection(connectionString);
            connection.Open();

            string query = @"DELETE FROM apartment
            WHERE apartment_number = @apartment_number";

            using var command = new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@apartment_number", apartmentNumber);

            command.ExecuteNonQuery();
        }
    }
}