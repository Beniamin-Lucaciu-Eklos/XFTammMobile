using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMenuItems;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwMenuItems;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.SwMenuItems
{
    /// <summary>
    /// Web: SwMenuItems (TODO ADD DESCRIPTION)
    /// </summary>
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/framework/swmenuitems", ApiVersions.ApiVersion1)]
    [ApiExplorerSettings(IgnoreApi = true)]
    [ExcludeFromCodeCoverage]
    public class WebFrameworkSwMenuItemV1Controller : MdmAuthorizedController<ISwMenuItemV1UnitOfWork>
    {
        public WebFrameworkSwMenuItemV1Controller()
            : this(null)
        {
        }

        public WebFrameworkSwMenuItemV1Controller(ISwMenuItemV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override ISwMenuItemV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetSwMenuItemV1UnitOfWork(context);
        }

        /// <summary>
        /// Get a Sw Menu Items
        /// </summary>
        /// <version>1</version>
        /// <param name="id">User Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="SwMenuItemV1"/></returns>
        [Route("user/favorites/{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMenuItemV1>))]
        public TrnWebApiResult LoadForUserFavorites(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SwMenuItemV1Service.LoadForUserFavoritesApi(id, settings);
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
        /// Search Sw Menu Items
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="SwMenuItemV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="SwMenuItemV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<SwMenuItemV1>>))]
        public TrnWebApiResult Search([FromUri] SwMenuItemV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new SwMenuItemV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SwMenuItemV1Service.SearchForApi(filters, settings);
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
        /// Search Sw Menu Items for user
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="SwMenuItemV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="SwMenuItemV1"/> that matched the search criteria</returns>
        [Route("user/")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<SwMenuItemV1>>))]
        public TrnWebApiResult SearchForUser([FromUri] SwMenuItemV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new SwMenuItemV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SwMenuItemV1Service.SearchForUserApi(filters, settings);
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
        /// Search Sw Menu Items for user favorites
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="SwMenuItemV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="SwMenuItemV1"/> that matched the search criteria</returns>
        [Route("user/favorites")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<SwMenuItemV1>>))]
        public TrnWebApiResult SearchForUserFavorites([FromUri] SwMenuItemV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new SwMenuItemV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SwMenuItemV1Service.SearchForUserFavoritesApi(filters, settings);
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
        /// Creates a Sw Menu Items
        /// </summary>
        /// <version>1</version>
        /// <param name="swMenuItem">Menu Items to create</param>
        /// <returns>The created <see cref="SwMenuItemV1"/></returns>
        [Route("user/favorites")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMenuItemV1>))]
        public TrnWebApiResult CreateForUserFavorites(SwMenuItemV1 swMenuItem)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwMenuItemV1Service.CreateForUserFavorites(swMenuItem);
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
        /// Deletes a Sw Menu Items
        /// </summary>
        /// <version>1</version>
        /// <param name="id">User Id of the <see cref="SwMenuItemV1"/> to delete</param>
        /// <returns></returns>
        [Route("user/favorites/{id}")]
        [HttpDelete]
        [SwaggerResponse(typeof(TrnDataOutcome<int>))]
        public TrnWebApiResult DeleteForUserFavorites(string id)
        {
            try
            {
                return DeleteResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwMenuItemV1Service.DeleteForUserFavorites(id);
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