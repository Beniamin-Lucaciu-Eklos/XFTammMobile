using System;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Maps;
using Terranova.EIP.Plugin.MDM.BL.Logic.Maps;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Tamm.Maps
{
    /*
    [ApiExplorerSettings(IgnoreApi = true)]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/tammabbymaps", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebTammAbbyMapsV1Controller : MdmAuthorizedController<IMdmUnitOfWork>
    {
        public WebTammAbbyMapsV1Controller()
            : this(null)
        {
        }

        public WebTammAbbyMapsV1Controller(IMdmUnitOfWork uow)
            : base(uow)
        {
        }

        public override IMdmUnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetMdmV1UnitOfWork(context);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <version>1</version>
        /// <param name="id"></param>
        /// <param name="settings"></param>
        /// <returns></returns>
        [Route("meters/{id}")]
        [HttpGet]
        public TrnWebApiResult LoadMeter(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    MapsLogic logic = new MapsLogic(UnitOfWork.Context);
                    var outcome = logic.LoadMeterForApiV1(id, settings, null);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        [Route("alarms")]
        [HttpGet]
        public TrnWebApiResult SearchAlarms([FromUri] MeterAlarmsFilters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new MeterAlarmsFilters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var logic = new MapsLogic(UnitOfWork.Context);
                    var outcome = logic.SearchMetersAlarmsV1(filters, settings, UnitOfWork);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        [Route("alarms/fixing/{id}")]
        [HttpPut]
        public TrnWebApiResult ResolveAlarm(string id)
        {
            try
            {
                throw new TrnNotSupportedException();
                //return OkResultOrFail(() =>
                //{
                //    var logic = new MapsLogic(UnitOfWork.Context);
                //    var outcome = logic.SearchMetersAlarmsV1(filters.Date, filters.Status, filters.Kind, filters.MeterId, null);
                //    return outcome;
                //});
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }
    }

    */
}