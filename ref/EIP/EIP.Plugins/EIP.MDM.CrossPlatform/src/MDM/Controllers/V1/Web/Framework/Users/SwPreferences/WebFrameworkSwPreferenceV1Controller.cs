using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwPreferences;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwPreferences;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.Users.SwPreferences
{
    /// <summary>
    /// Web: Sw Preferences (TODO ADD DESCRIPTION)
    /// </summary>
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/framework/userswpreferences", ApiVersions.ApiVersion1)]
    [ApiExplorerSettings(IgnoreApi = true)]
    [ExcludeFromCodeCoverage]
    public class WebFrameworkSwPreferenceV1Controller : MdmAuthorizedController<ISwPreferenceV1UnitOfWork>
    {
        public WebFrameworkSwPreferenceV1Controller()
            : this(null)
        {
        }

        public WebFrameworkSwPreferenceV1Controller(ISwPreferenceV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override ISwPreferenceV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetSwPreferenceV1UnitOfWork(context);
        }

        /// <summary>
        /// Get a sw preference
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Preference Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="SwPreferenceV1"/></returns>
        [Route("{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<SwPreferenceV1>))]
        public TrnWebApiResult Load(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SwPreferenceV1Service.LoadForApi(id, settings);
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
        /// Search preferences
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="SwPreferenceV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref = "SwPreferenceV1" /> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<SwPreferenceV1>>))]
        public TrnWebApiResult Search([FromUri] SwPreferenceV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new SwPreferenceV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SwPreferenceV1Service.SearchForApi(filters, settings);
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
        /// Creates a preference
        /// </summary>
        /// <version>1</version>
        /// <param name="swPreference">Preference to create</param>
        /// <returns>The created <see cref = "SwPreferenceV1" /></returns>
        [Route()]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwPreferenceV1>))]
        public TrnWebApiResult Create(SwPreferenceV1 swPreference)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwPreferenceV1Service.Create(swPreference);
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
        /// Creates or Updates a list of preferences
        /// </summary>
        /// <version>1</version>
        /// <param name="swPreferences">Preference to create</param>
        /// <returns>The created <see cref = "SwPreferenceV1" /></returns>
        [Route("dataset/")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<SwPreferenceV1>>))]
        public TrnWebApiResult CreateForDataSet(List<SwPreferenceV1> swPreferences)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwPreferenceV1Service.CreateForDataSet(swPreferences);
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
        /// Updates a preference
        /// </summary>
        /// <version>1</version>
        /// <param name="swPreference">Preference to update</param>
        /// <returns>The updated <see cref = "SwPreferenceV1" /></returns>
        [Route()]
        [HttpPut]
        [SwaggerResponse(typeof(TrnDataOutcome<SwPreferenceV1>))]
        public TrnWebApiResult Update(SwPreferenceV1 swPreference)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwPreferenceV1Service.Update(swPreference);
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
        /// Deletes a preference
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Preference Id of the <see cref="SwPreferenceV1"/> to delete</param>
        /// <returns></returns>
        [Route("{id}")]
        [HttpDelete]
        [SwaggerResponse(typeof(TrnDataOutcome<int>))]
        public TrnWebApiResult Delete(string id)
        {
            try
            {
                return DeleteResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwPreferenceV1Service.Delete(id);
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