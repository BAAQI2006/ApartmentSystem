using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using ApartmentSystem.Models;
using ApartmentSystem.Repositories;

namespace ApartmentSystem.Services
{
    public class ApartmentService
    {
        private readonly ApartmentRepository apartmentRepository;

        public ApartmentService()
        {
            apartmentRepository = new ApartmentRepository();
        }

        public void AddApartment(Apartment apartment)
        {
            apartmentRepository.AddApartment(apartment);
        }

        public Apartment GetApartment(string apartmentNumber)
        {
            return apartmentRepository.GetApartment(apartmentNumber);
        }

        public List<Apartment> GetAllApartments()
        {
            return apartmentRepository.GetAllApartments();
        }

        public void UpdateApartment(Apartment apartment)
        {
            apartmentRepository.UpdateApartment(apartment);
        }

        public void DeleteApartment(string apartmentNumber)
        {
            apartmentRepository.DeleteApartment(apartmentNumber);
        }
    }
}