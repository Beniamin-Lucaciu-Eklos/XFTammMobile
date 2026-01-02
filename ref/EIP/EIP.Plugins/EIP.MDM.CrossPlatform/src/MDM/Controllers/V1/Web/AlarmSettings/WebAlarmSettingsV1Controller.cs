using NSwag.Annotations;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.AlarmSettings
{
    [SwaggerTag("WebAlarmSettingsV1", AddToDocument = true, Description = "Alarm configuration")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/alarmsettings", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebAlarmSettingsV1Controller : MdmAuthorizedController<IAlarmSettingsV1UnitOfWork>
    {
        public WebAlarmSettingsV1Controller()
            : this(null)
        {
        }

        public WebAlarmSettingsV1Controller(IAlarmSettingsV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IAlarmSettingsV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(context);
        }

        /// <summary>
        /// Get device alarm electric settings
        /// </summary>
        /// <version>1</version>
        /// <param name="companyId">Company Id</param>
        /// <param name="settings">Search settings: see <see cref="TrnSearchSettingsV1"/></param>      
        /// <returns>A <see cref="DeviceAlarmElectricSettingsV1"/></returns>
        [Route("device/electric/{companyId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<DeviceAlarmElectricSettingsV1>))]
        public TrnWebApiResult LoadDeviceAlarmElectricSettings(string companyId, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.AlarmSettingsV1Service.LoadDeviceAlarmElectricSettingsForApi(companyId, settings);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Updates a device alarm electric settings
        /// </summary>
        /// <version>1</version>
        /// <param name="companyId">Company Id</param>        
        /// <param name="alarmSettings">Device alarm electric settings</param>        
        /// <returns>A <see cref="DeviceAlarmElectricSettingsV1"/></returns>
        [Route("device/electric/{companyId}")]
        [HttpPut]
        [SwaggerResponse(typeof(TrnDataOutcome<DeviceAlarmElectricSettingsV1>))]
        public TrnWebApiResult UpdateDeviceAlarmElectricSettings(string companyId, DeviceAlarmElectricSettingsV1 alarmSettings)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.AlarmSettingsV1Service.UpdateDeviceAlarmElectricSettingsForApi(companyId, alarmSettings);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Get device event alarm electric settings
        /// </summary>
        /// <version>1</version>
        /// <param name="companyId">Company Id</param>  
        /// <param name="settings">Search settings: see <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="DeviceEventAlarmElectricSettingsV1"/></returns>
        [Route("deviceevent/electric/{companyId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<DeviceEventAlarmElectricSettingsV1>))]
        public TrnWebApiResult LoadDeviceEventAlarmElectricSettings(string companyId, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.AlarmSettingsV1Service.LoadDeviceEventAlarmElectricSettingsForApi(companyId, settings);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Updates a device event alarm electric settings
        /// </summary>
        /// <version>1</version>
        /// <param name="companyId">Company Id</param>    
        /// <param name="alarmSettings">Device event alarm electric settings</param>    
        /// <returns>A <see cref="DeviceEventAlarmElectricSettingsV1"/></returns>
        [Route("deviceevent/electric/{companyId}")]
        [HttpPut]
        [SwaggerResponse(typeof(TrnDataOutcome<DeviceEventAlarmElectricSettingsV1>))]
        public TrnWebApiResult UpdateDeviceEventAlarmElectricSettings(string companyId, DeviceEventAlarmElectricSettingsV1 alarmSettings)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.AlarmSettingsV1Service.UpdateDeviceEventAlarmElectricSettingsForApi(companyId, alarmSettings);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }



        /// <summary>
        /// Get measurement alarm electric settings
        /// </summary>
        /// <version>1</version>
        /// <param name="companyId">Company Id</param>  
        /// <param name="settings">Search settings: see <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="MeasurementAlarmElectricSettingsV1"/></returns>
        [Route("measurement/electric/{companyId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<MeasurementAlarmElectricSettingsV1>))]
        public TrnWebApiResult LoadMeasurementAlarmElectricSettings(string companyId, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.AlarmSettingsV1Service.LoadMeasurementAlarmElectricSettingsForApi(companyId, settings);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Updates a measurement alarm electric settings
        /// </summary>
        /// <version>1</version>
        /// <param name="companyId">Company Id</param>    
        /// <param name="alarmSettings">Measurement alarm electric settings</param>    
        /// <returns>A <see cref="MeasurementAlarmElectricSettingsV1"/></returns>
        [Route("measurement/electric/{companyId}")]
        [HttpPut]
        [SwaggerResponse(typeof(TrnDataOutcome<MeasurementAlarmElectricSettingsV1>))]
        public TrnWebApiResult UpdateMeasurementAlarmElectricSettings(string companyId, MeasurementAlarmElectricSettingsV1 alarmSettings)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.AlarmSettingsV1Service.UpdateMeasurementAlarmElectricSettingsForApi(companyId, alarmSettings);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }
        
    }
}