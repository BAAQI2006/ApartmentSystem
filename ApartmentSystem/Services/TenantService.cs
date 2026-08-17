using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApartmentSystem.Models;
using ApartmentSystem.Repositories;

namespace ApartmentSystem.Services
{
    public class TenantService
    {
          private readonly TenantRepository tenantRepository;

        public TenantService()
        {
            tenantRepository = new TenantRepository();
        }

        public void AddTenant(Tenant tenant)
        {
            tenantRepository.AddTenant(tenant);
        }

        public Tenant GetTenant(int tenantId)
        {
            return tenantRepository.GetTenant(tenantId);
        }

        public List<Tenant> GetAllTenants()
        {
            return tenantRepository.GetAllTenants();
        }

        public void UpdateTenant(Tenant tenant)
        {
            tenantRepository.UpdateTenant(tenant);
        }

        public void DeleteTenant(int tenantId)
        {
            tenantRepository.DeleteTenant(tenantId);
        }
    }
}