using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.Users;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Users;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Operators;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users.Auth;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1
{
    public class MdmV1UnitOfWork : MdmUnitOfWork
    {
        public MdmV1UnitOfWork(IMdmUnitOfWork parent)
            : base(parent, new MdmCoreServicesDIFactory())
        {
        }

        public MdmV1UnitOfWork(IMdmContext context)
            : base(context, new MdmCoreServicesDIFactory())
        {
        }

        public override void CheckCurrentUserAndAcquireIt(string operatorCode, string token, string operatorId, string operatorName)
        {
            CheckCurrentUserAndAcquireItV1(this, operatorCode, token, operatorId, operatorName);
        }

        public static void CheckCurrentUserAndAcquireItV1(IMdmUnitOfWork uow, string operatorCode, string token, string operatorId, string operatorName)
        {
            var repoUsers = new UserV1DbRepository() { UnitOfWork = uow };
            var repoEIP = new AuthV1EIPRepository() { UnitOfWork = uow };
            var repoOperators = new OperatorV1DbRepository() { UnitOfWork = uow };
            var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
            var svcUsers = new UserV1Service(repoUsers, repoEIP, repoCompanies, repoOperators) { UnitOfWork = uow };

            var filters = new UserV1Filters()
            {
                InternalId = new TrnStringArrayFilter(operatorCode)
            };

            UserV1 userV1 = svcUsers.Search(false, filters, new TrnSearchSettingsV1()).FirstOrDefault();
            if (userV1 == null)
                throw new TrnUnauthorizeException(uow.Resources, $"Invalid operator with code:{operatorCode}");

            if (userV1.Operators?.Count() > 0)
            {
                if (!operatorId.IsNullOrWhiteSpace())
                {
                    bool exists = userV1.Operators?.Any(x => x.Id == operatorId) ?? false;
                    if (!exists)
                        operatorId = userV1.Operators.First().Id;
                }
                else
                {
                    operatorId = userV1.Operators.First().Id;
                }
            }

            IMdmUser user = repoUsers.MapMdmUser(userV1, token);
            user.IsLoggedIn = true;
            user.CompanyProfileId = userV1.CompanyProfile.Id;
            user.CompanyProfileKind = userV1.CompanyProfile.Kind.Value.Value;
            user.CompanyIdItems.AddRange(userV1.Operators?.Select(x => x.Company.Id) ?? new string[] { });
            user.OperatorId = operatorId;
            user.OperatorDescription = userV1.Operators?.Where(x => x.Id == operatorId).FirstOrDefault()?.Description;
            var availableCompanies = uow.Framework.SearchForLoggedUserAvailableCompanies(new CompanyV1Filters(), new TrnSearchSettingsV1())?.ToList() ?? new List<CompanyV1>();
            user.CompanyIdAvailableItems.AddRange(availableCompanies?.Select(x => x.Id) ?? new string[] { });
            user.IsAdmin = userV1.IsAdmin;

            uow.Context.User.Acquire(user);
        }
    }
}