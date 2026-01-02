using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Customers
{
    /// <summary>
    /// Web: Customers (TODO ADD DESCRIPTION)
    /// </summary>
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/customers", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebCustomerV1Controller : MdmAuthorizedController<ICustomerV1UnitOfWork>
    {
        public WebCustomerV1Controller()
            : this(null)
        {
        }

        public WebCustomerV1Controller(ICustomerV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override ICustomerV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetCustomerV1UnitOfWork(context);
        }

        /// <summary>
        /// Get Customer
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Customer Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="CustomerV1"/></returns>
        [Route("{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<CustomerV1>))]
        public TrnWebApiResult Load(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.CustomerV1Service.LoadForApi(id, settings);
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
        /// Get Customer (with attachments)
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Customer Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="CustomerExtendedEditV1"/></returns>
        [Route("{id}/extended")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<CustomerExtendedEditV1>))]
        public TrnWebApiResult LoadForExtended(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.CustomerV1Service.LoadForExtendedForApi(id, settings);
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
        /// Search Customers
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="CustomerV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="CustomerV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<CustomerV1>>))]
        public TrnWebApiResult Search([FromUri] CustomerV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new CustomerV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.CustomerV1Service.SearchForApi(filters, settings);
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
        /// Enqueue a report on customers
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="CustomerV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport([FromUri] CustomerV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    filters = filters ?? new CustomerV1Filters();
                    settings = settings ?? new TrnReportSettingsV1();

                    var outcome = UnitOfWork.CreateReport(PluginSettings.TAMMPluginCode, TrnConstraints.Empty, filters, settings,
                                                            new SwMassiveOperationBroadcaster(), new NotificationBroadcaster(),
                                                            isAsync: AsyncAllowed);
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
        /// Creates a customer
        /// </summary>
        /// <version>1</version>
        /// <param name="customer">Customer to create</param>
        /// <returns>The created <see cref="CustomerV1"/></returns>
        [Route()]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<CustomerV1>))]
        public TrnWebApiResult Create(CustomerV1 customer)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var outcome = UnitOfWork.CustomerV1Service.Create(customer);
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
        /// Creates a customer (with attachments)
        /// </summary>
        /// <version>1</version>
        /// <param name="customer">Customer to create</param>
        /// <returns>The created <see cref="CustomerExtendedV1"/></returns>
        [Route("extended")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<CustomerExtendedV1>))]
        public TrnWebApiResult CreateForExtended(CustomerExtendedEditV1 customer)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var outcome = UnitOfWork.CustomerV1Service.CreateForExtended(customer);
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
        /// Updates a customer
        /// </summary>
        /// <version>1</version>
        /// <param name="customer">Customer to update</param>
        /// <returns>The updated <see cref="CustomerV1"/></returns>
        [Route()]
        [HttpPut]
        [SwaggerResponse(typeof(TrnDataOutcome<CustomerV1>))]
        public TrnWebApiResult Update(CustomerV1 customer)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.CustomerV1Service.Update(customer);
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
        /// Updates a customer (with attachments)
        /// </summary>
        /// <version>1</version>
        /// <param name="customer">Customer to create</param>
        /// <returns>The created <see cref="CustomerExtendedV1"/></returns>
        [Route("extended")]
        [HttpPut]
        [SwaggerResponse(typeof(TrnDataOutcome<CustomerExtendedV1>))]
        public TrnWebApiResult UpdateForExtended(CustomerExtendedEditV1 customer)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.CustomerV1Service.UpdateForExtended(customer);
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
        /// Deletes a Customer
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Customer Id</param>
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
                    var outcome = UnitOfWork.CustomerV1Service.Delete(id);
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
        /// Deletes a Customer
        /// </summary>
        /// <version>1</version>
        /// <param name="idItems">List of Id of the <see cref="CustomerV1"/> to delete</param>
        /// <returns></returns>
        [Route()]
        [HttpDelete]
        [SwaggerResponse(typeof(TrnDataOutcome<int>))]
        public TrnWebApiResult DeleteForDataSet([FromUri] List<string> idItems)
        {
            try
            {
                return DeleteResultOrFail(() =>
                {
                    var outcome = UnitOfWork.CustomerV1Service.DeleteForDataSet(idItems);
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