using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace TammMobile.Core.Data
{
    public static class CompanyMappingHelper
    {
        public static DbCompany MapDbCompany(CompanyV1 company)
        {
            return new DbCompany
            {
                Id = company.Id,
                ExternalId = company.ExternalId,
                InternalId = company.InternalId,
                Name = company.Description
            };
        }
    }
}