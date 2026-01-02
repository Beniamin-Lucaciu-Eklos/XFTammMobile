using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Http.Controllers;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.App;
using Terranova.WebApi.Controllers;

namespace Terranova.EIP.Plugin.MDM.Controllers
{
    public abstract class MdmUnauthorizedController<TUnitOfWork>
        : TrnWebApiUnauthorizedController<TUnitOfWork>
        where TUnitOfWork : IMdmUnitOfWork
    {
        protected MdmUnauthorizedController(TUnitOfWork uow)
            : base(uow)
        {
        }

        protected override void Initialize(HttpControllerContext controllerContext)
        {
            base.Initialize(controllerContext);
        }

        public IMdmContext BuildContext()
        {
            IMdmContext context = MdmApplication.Current.ContextFactory.Create(WAC.IDN);
            return context;
        }

        public override IReadOnlyDictionary<Type, HttpStatusCode> ExceptionStatusCodes => ControllerHelper.ExceptionStatusCodes;
    }
}