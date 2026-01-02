using System;
using System.Net;
using System.Text;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Users;
using Terranova.EIP.Model.Auth.WebServices;
using Terranova.EIP.Plugin.MDM.App;
using Terranova.WebApi.RealTime;

namespace Terranova.EIP.Plugin.MDM.RealTime
{
    //[HubAuthorize]
    public abstract class MdmBaseHub : TrnHub
    {
        protected MdmBaseHub()
        {
            Connected += OnConnected;
            BeforeJoinGroup += OnBeforeJoinGroup;
        }

        public static string GroupNameFromUserId(string userId)
        {
            return userId.ToMD5(Encoding.ASCII);
        }

        protected override ITrnLogger GetLogger()
        {
            return MdmApplication.Current.Container.Resolve<ITrnLogger>();
        }

        protected override ITrnUser AuthenticateClient()
        {
            var token = Context.QueryString["tk"].Replace(" ", "+");
            var mde = Context.QueryString["mde"];
            AuthWebServiceContext authContext = null;

            try
            {
                var tkn = Terranova.EIP.Model.Auth.AuthToken.Load(token);
                tkn.CurrentMode = mde;

                authContext = new AuthWebServiceContext(null, null, $"{tkn}", false);
            }
            catch (Exception)
            {
                throw new HttpResponseException(HttpStatusCode.Unauthorized);
            }

            var context = MdmApplication.Current.ContextFactory.Create(authContext.IDN);

            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(context))
            {
                try
                {
                    uow.CheckCurrentUserAndAcquireIt(authContext.DataOperator.OperatorCode, token, null);
                }
                catch (Exception ex)
                {
                    uow.Logger.WriteError(ex);
                    throw new HttpResponseException(HttpStatusCode.Unauthorized);
                }

                return uow.Context.User;
            }
        }

        protected virtual void OnConnected(object sender, TrnHubEventArgs e)
        {
            string groupName = GroupNameFromUserId(CurrentUser.Id);
            Groups.Add(Context.ConnectionId, groupName);
            Clients.Caller.currentGroup(groupName);
        }

        protected virtual void OnBeforeJoinGroup(object sender, TrnHubEventArgs e)
        {
            e.Cancel = true;
        }
    }
}