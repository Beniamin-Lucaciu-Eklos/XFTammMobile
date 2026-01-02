using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MDMCOMTRACE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CommunicationsTraceLogged
{
    public class CommunicationsTraceLoggedV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ICommunicationsTraceLoggedV1Repository
    {
        public InternalCommunicationsTraceBufferedV1 Create(InternalCommunicationsTraceBufferedV1 dto)
        {
            try
            {
                var mdmComTrace = CommunicationsTraceLoggedV1MappingHelper.MapInternalCommunicationsTraceLoggedV1(dto, UnitOfWork.Context);

                // (!!!) Note: mdmComTraceCreated returned without value in Id property
                var mdmComTraceCreated = M_MDMCOMTRACEDB.Create(mdmComTrace, UnitOfWork);

                var dtoCreated = CommunicationsTraceLoggedV1MappingHelper.MapInternalCommunicationsTraceBufferedV1(mdmComTraceCreated, UnitOfWork.Context);
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalCommunicationsTraceBufferedV1> CreateForDataSet(List<InternalCommunicationsTraceBufferedV1> dtoItems)
        {
            try
            {
                var mdmComTraceItems = CommunicationsTraceLoggedV1MappingHelper.MapInternalCommunicationsTraceLoggedV1(dtoItems, UnitOfWork.Context);

                M_MDMCOMTRACEDB.BulkCreate(mdmComTraceItems, UnitOfWork);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int Cleanup(uint thresholdDays, int maxItems)
        {
            try
            {
                return M_MDMCOMTRACEDB.CleanUp(thresholdDays, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalCommunicationsTraceLoggedV1 Load(string id)
        {
            try
            {
                InternalCommunicationsTraceLoggedV1 item = null;

                var keyMdmComTrace = TrnModelKey.FromId<M_MDMCOMTRACEKEY>(id, UnitOfWork.Encryptor);

                var mdmComTrace = M_MDMCOMTRACEDB.Load(keyMdmComTrace, UnitOfWork);

                if (mdmComTrace != null)
                    item = CommunicationsTraceLoggedV1MappingHelper.MapInternalCommunicationsTraceLoggedV1(mdmComTrace, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalCommunicationsTraceLoggedV1> Search(CommunicationsTraceLoggedV1Filters filters)
        {
            try
            {
                var items = new List<InternalCommunicationsTraceLoggedV1>();

                var keyMdmComTrace = new TrnModelKeyArrayFilter<M_MDMCOMTRACEKEY>(filters.CommunicationId, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                var mdmComTraceList = M_MDMCOMTRACEDB.Search(keyMdmComTrace, keySinfo, filters.CommunicationTimestamp, filters.ExternalSystem, filters.Technology, filters.CommunicationTypeForQueueTechnology, filters.CommunicationRawValue, filters.Direction, filters.CommunicationStatus, filters.CommunicationStatusDetails, filters.ContentType, filters.Url, filters.Address, filters.AdditionalInfo, UnitOfWork);

                foreach (var mdmComTrace in mdmComTraceList)
                    items.Add(CommunicationsTraceLoggedV1MappingHelper.MapInternalCommunicationsTraceLoggedV1(mdmComTrace, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalCommunicationsTraceLoggedExtendedV1 LoadForExtended(string id)
        {
            try
            {
                InternalCommunicationsTraceLoggedExtendedV1 item = null;

                var keyMdmComTrace = TrnModelKey.FromId<M_MDMCOMTRACE>(id, UnitOfWork.Encryptor);

                var mdmComTraceEx = M_MDMCOMTRACEDB.LoadForExtended(keyMdmComTrace, UnitOfWork);

                if (mdmComTraceEx != null)
                    item = CommunicationsTraceLoggedV1MappingHelper.MapInternalCommunicationsTraceLoggedExtendedV1(mdmComTraceEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalCommunicationsTraceLoggedExtendedV1> SearchForExtended(CommunicationsTraceLoggedV1Constraints constraints, CommunicationsTraceLoggedV1Filters filters, TrnSearchSettingsV1 settings, bool rawValueIsPreview = false)
        {
            try
            {
                var items = new List<InternalCommunicationsTraceLoggedExtendedV1>();

                TrnModelKeyArrayFilter<M_MDMCOMTRACEKEY> keyMdmComTrace = null;
                if (filters.CommunicationId.IsApplicable())
                {
                    try
                    {
                        keyMdmComTrace = new TrnModelKeyArrayFilter<M_MDMCOMTRACEKEY>(filters.CommunicationId, UnitOfWork.Encryptor);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex);
                        return new List<InternalCommunicationsTraceLoggedExtendedV1>();
                    }
                }

                TrnModelKeyArrayFilter<SINFOKEY> keySinfo = null;
                if (filters.CompanyId.IsApplicable())
                {
                    try
                    {
                        keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex);
                        return new List<InternalCommunicationsTraceLoggedExtendedV1>();
                    }
                }

                var mdmComTraceExList = M_MDMCOMTRACEDB.SearchForExtended(keyMdmComTrace, keySinfo, filters.CommunicationTimestamp, filters.ExternalSystem, filters.Technology, filters.CommunicationTypeForQueueTechnology, filters.CommunicationRawValue, rawValueIsPreview, filters.Direction, filters.CommunicationStatus, filters.CommunicationStatusDetails, filters.ContentType, filters.Url, filters.Address, filters.AdditionalInfo, settings.MaxItems, UnitOfWork);

                foreach (var mdmComTraceEx in mdmComTraceExList)
                    items.Add(CommunicationsTraceLoggedV1MappingHelper.MapInternalCommunicationsTraceLoggedExtendedV1(mdmComTraceEx, UnitOfWork.Context));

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
