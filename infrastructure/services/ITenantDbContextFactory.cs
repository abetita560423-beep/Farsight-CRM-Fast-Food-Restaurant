using System;
using System.Collections.Generic;
using System.Text;
using Farsight.infrastructure.data;

namespace Farsight.infrastructure.services
{
    public interface ITenantDatabaseContextFactory
    {
        Task<TenantCRMDbContext> CreateAsync(int companyId);
    }
}