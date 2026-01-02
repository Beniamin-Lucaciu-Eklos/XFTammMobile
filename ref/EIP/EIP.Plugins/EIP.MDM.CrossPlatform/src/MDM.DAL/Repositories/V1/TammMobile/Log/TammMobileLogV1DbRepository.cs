using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Log;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBLOG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.Log
{
    public class TammMobileLogV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ITammMobileLogV1Repository
    {
        public List<TammMobileLogExtendedV1> Search(TammMobileLogV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new TammMobileLogV1Filters();

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);
                var keyOpe = new TrnModelKeyArrayFilter<OPEKEY>(filters.OperatorId, UnitOfWork.Encryptor);

                M_MOBHHTKEY keyHht = null;
                if (filters.HandHeldId.IsApplicable())
                    keyHht = M_MOBHHTKEY.FromId(filters.HandHeldId.Value);

                var filterCode = filters.SourceCode.ConvertToInternalWorkOrderCode();

                List<M_MOBLOGEx> m_moblogExItems = M_MOBLOGDB.SearchForExtended(keySinfo, filters.Description, filters.Timestamp, filters.Operator, filters.LogKind, filters.Activity, filters.Result, filters.TargetExternalId, filterCode, filters.Service, filters.SupplyPointCode, keyHht, keyOpe, settings.MaxItems, UnitOfWork);

                var logItems = new List<TammMobileLogExtendedV1>();

                foreach (var m_moblogEx in m_moblogExItems)
                {
                    var log = TammMobileLogV1MappingHelper.MapTammMobileLogExtendedV1(m_moblogEx, UnitOfWork.Context);
                    logItems.Add(log);
                }

                return logItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TammMobileLogV1 Load(string id)
        {
            try
            {
                M_MOBLOGKEY keyM_moblog = TrnModelKey.FromId<M_MOBLOGKEY>(id, UnitOfWork.Encryptor);
                M_MOBLOG m_moblog = M_MOBLOGDB.Load(keyM_moblog, UnitOfWork);
                TammMobileLogV1 item = TammMobileLogV1MappingHelper.MapTammMobileLogV1(m_moblog, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TammMobileLogExtendedV1 LoadForExtended(string id)
        {
            try
            {
                M_MOBLOGKEY keyM_moblog = TrnModelKey.FromId<M_MOBLOGKEY>(id, UnitOfWork.Encryptor);
                var m_moblogEx = M_MOBLOGDB.LoadForExtended(keyM_moblog, UnitOfWork);

                if (m_moblogEx == null)
                    return null;

                var item = TammMobileLogV1MappingHelper.MapTammMobileLogExtendedV1(m_moblogEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TammMobileLogV1 Create(TammMobileLicenseLogRawDataV1 dto)
        {
            try
            {
                M_MOBLOG m_moblog = TammMobileLogV1MappingHelper.MapTammMobileLicenseLogRawDataV1(dto, UnitOfWork.Context);
                m_moblog = M_MOBLOGDB.Create(m_moblog, UnitOfWork);

                TammMobileLogV1 dtoCreated = TammMobileLogV1MappingHelper.MapTammMobileLogV1(m_moblog, UnitOfWork.Context);
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TammMobileLogV1 Create(TammMobileDeviceSecurityKeysLogRawDataV1 dto)
        {
            try
            {
                M_MOBLOG m_moblog = TammMobileLogV1MappingHelper.MapTammMobileDeviceSecurityKeysLogRawDataV1(dto, UnitOfWork.Context);
                m_moblog = M_MOBLOGDB.Create(m_moblog, UnitOfWork);

                TammMobileLogV1 dtoCreated = TammMobileLogV1MappingHelper.MapTammMobileLogV1(m_moblog, UnitOfWork.Context);
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}