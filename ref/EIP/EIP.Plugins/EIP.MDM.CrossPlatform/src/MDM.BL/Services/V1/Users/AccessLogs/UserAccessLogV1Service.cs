using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.AccessLogs;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Users.AccessLogs
{
    public class UserAccessLogV1Service : MdmV1Service<IMdmUnitOfWork>, IUserAccessLogV1Service
    {
        private readonly IUserAccessLogV1Repository _repoUserAccessLogs;
        private readonly IUserV1Repository _repoUsers;

        public UserAccessLogV1Service(IUserAccessLogV1Repository repoUserAccessLogs, IUserV1Repository repoUsers)
        {
            _repoUserAccessLogs = repoUserAccessLogs;
            _repoUsers = repoUsers;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoUserAccessLogs.UnitOfWork = UnitOfWork;
            _repoUsers.UnitOfWork = UnitOfWork;
        }

        public List<UserAccessLogV1> Search(UserAccessLogV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);
                List<UserAccessLogV1> accessLogItems = _repoUserAccessLogs.Search(filters, settings);
                List<string> operatorCodeItems = accessLogItems?.Select(i => i.Id).Distinct().ToList();

                if (operatorCodeItems == null || operatorCodeItems.Count == 0)
                    return new List<UserAccessLogV1>();

                var userFilters = new UserV1Filters()
                {
                    InternalId = new TrnStringArrayFilter(operatorCodeItems?.ToArray())
                };

                List<UserV1> userItems = _repoUsers.Search(userFilters, settings);
                List<UserAccessLogV1> res = new List<UserAccessLogV1>();
                if (userItems != null)
                    res = (from users in userItems
                           join logs in accessLogItems on users.InternalId equals logs.Id
                           select new UserAccessLogV1
                           {
                               UserName = users.UserName,
                               FirstName = users.FirstName,
                               LoginDate = logs.LoginDate,
                               LoginResult = logs.LoginResult,
                               Id = users.Id,
                               InternalId = users.InternalId,
                               Email = users.Email,
                               IpAddress = logs.IpAddress,
                               CompanyProfile = users.CompanyProfile,
                               Status = users.Status
                           }).ToList();
                res.AddRange(accessLogItems.Where(x => x.LoginResult == TrnLoginResult.Failed));
                res = res.OrderBy(x => x.LoginDate).ToList();
                if (settings != null && settings.MaxItems > 0)
                    res = res.Take(settings.MaxItems).ToList();
                return res;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
        public void ValidateSearchFilters(UserAccessLogV1Filters filters)
        {
            filters.Username?.Validate(TrnFilterMode.Equal);

            filters.LoginDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);

            if (filters.LoginDate != null && filters.LoginDate.IsValid == false)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.LoginDate.ToKvp(filters.LoginDate));

            filters.LoginResult?.Validate(TrnFilterMode.Equal);

            filters.Ip?.Validate(TrnFilterMode.Equal);
        }

        public TrnDtoCollection SearchForReport(UserAccessLogV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<UserAccessLogV1> items = Search(filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(UserAccessLogV1Filters userFilters, TrnSearchSettingsV1 searchSettings)
        {
            try
            {
                List<UserAccessLogV1> item = Search(userFilters, searchSettings);
                TrnDtoCollection apiDtoCollection = item.FilterPropertiesMany(UnitOfWork.Context.Data.Settings.Dto);
                return apiDtoCollection.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
