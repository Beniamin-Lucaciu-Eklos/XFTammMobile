using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Invoke.WSAUTHFrontend;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.AccessLogs;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users.AccessLogs
{
    public class UserAccessLogV1EIPRepository : MdmV1DbRepository<IMdmUnitOfWork>, IUserAccessLogV1Repository
    {
        public List<UserAccessLogV1> Search(UserAccessLogV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                string token = UnitOfWork.Context.User.Token;

                List<UserAccessLogV1> items = new List<UserAccessLogV1>();

                DateTime? startDate = DateTime.MinValue;
                DateTime? endDate = DateTime.Now;
                if (filters.LoginDate != null)
                {
                    if (filters.LoginDate.Mode.Equals(TrnFilterMode.GreaterOrEqual))
                    {
                        startDate = filters.LoginDate.FromValue.Value;
                    }

                    if (filters.LoginDate.Mode.Equals(TrnFilterMode.LesserOrEqual))
                    {
                        endDate = filters.LoginDate.ToValue.Value;
                    }

                    if (filters.LoginDate.Mode.Equals(TrnFilterMode.Between))
                    {
                        startDate = filters.LoginDate.FromValue.Value;
                        endDate = filters.LoginDate.ToValue.Value;
                    }
                }
                string username = null;
                if (filters.Username != null)
                    username = filters.Username.IsValid ? filters.Username.Value : null;

                EventType? eventType = null;
                if (filters.LoginResult != null)
                {
                    eventType = UserAccessLogV1MappingHelper.MapTrnLoginResult(filters.LoginResult.Value.Value);
                }

                string ip = null;
                if (filters.Ip != null)
                    ip = filters.Ip.IsValid ? filters.Ip.Value : null;

                OutcomeLogger res = Model.Auth.AuthLogic.AuthInvoke(o =>
                    o.Logger(token, startDate, endDate, ip, username, null, null, eventType));

                if (res == null || res.IsValid == false)
                    throw new TrnCriticalException(UnitOfWork.Resources, $"Invalid OutcomeLogger { res?.Detail}", res?.Description, null);

                foreach (vLog log in res.Logs)
                {
                    var item = UserAccessLogV1MappingHelper.MapUserAccessLogs(log);
                    if (item != null)
                    {
                        items.Add(item);
                    }
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
