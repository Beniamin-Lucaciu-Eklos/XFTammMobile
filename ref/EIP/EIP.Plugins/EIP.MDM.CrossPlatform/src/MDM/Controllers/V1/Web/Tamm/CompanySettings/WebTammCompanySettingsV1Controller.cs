using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanySettings;
using Terranova.EIP.Plugin.MDM.BL.Logic;
using Terranova.WebApi.Data;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Tamm.CompanySettings
{
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/tammcompanysettings", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebTammCompanySettingsV1Controller : MdmAuthorizedController<IMdmUnitOfWork>
    {
        public WebTammCompanySettingsV1Controller()
            : this(null)
        {
        }

        public WebTammCompanySettingsV1Controller(IMdmUnitOfWork uow)
            : base(uow)
        {
        }

        public override IMdmUnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetMdmV1UnitOfWork(context);
        }

        /// <summary>
        /// Get the list of modules for selected Company ID
        /// </summary>
        /// <param name="companyID">Company id</param>
        /// <param name="settings">Settings</param>
        /// <version>1</version>
        /// <returns>List of modules for selected Company ID</returns>
        [Route()]
        [HttpGet]
        public TrnWebApiResult Get(string companyID, string settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    MdmSettingsLogic logic = new MdmSettingsLogic(UnitOfWork.Context);
                    var outcome = logic.Search(companyID, settings.Split(';'), null);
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
        /// Creates or updates a list of settings
        /// </summary>
        /// <param name="companyID"></param>
        /// <param name="settings">see <see cref="CompanySettingV1"/> </param>
        /// <returns>List of settings created or updated</returns>
        [Route()]
        [HttpPut]
        public TrnWebApiResult InsertOrUpdate([FromUri] string companyID, [FromBody] List<CompanySettingV1> settings)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    MdmSettingsLogic logic = new MdmSettingsLogic(UnitOfWork.Context);
                    var outcome = logic.InsertOrUpdate(companyID, settings, null);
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