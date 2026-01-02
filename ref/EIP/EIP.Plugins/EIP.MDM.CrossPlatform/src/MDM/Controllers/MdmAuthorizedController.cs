using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Http.Controllers;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.App;
using Terranova.WebApi.Controllers;

namespace Terranova.EIP.Plugin.MDM.Controllers
{
    public abstract class MdmAuthorizedController<TUnitOfWork>
        : TrnWebApiAuthorizedController<TUnitOfWork>
        where TUnitOfWork : IMdmUnitOfWork
    {
        protected MdmAuthorizedController(TUnitOfWork uow)
            : base(uow)
        {
        }

        protected override void Initialize(HttpControllerContext controllerContext)
        {
            base.Initialize(controllerContext);

            string operatorCode = GetEipOperatorCode();
            string token = GetAuthToken();
            string operatorId = GetOperatorId();

            UnitOfWork.CheckCurrentUserAndAcquireIt(operatorCode, token, operatorId);

            AssignCulture();
        }

        public IMdmContext BuildContext()
        {
            IMdmContext context = MdmApplication.Current.ContextFactory.Create(WAC.IDN);
            return context;
        }

        private void AssignCulture()
        {
            UnitOfWork.Context.User.LanguageTag.SetAsAppDomainCultures();
        }

        public override IReadOnlyDictionary<Type, HttpStatusCode> ExceptionStatusCodes => ControllerHelper.ExceptionStatusCodes;
    }
}