using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBACT;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.WFM;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.Settings;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.Licenses
{
    public class TammMobileLicenseV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ITammMobileLicenseV1Repository
    {
        public TammMobileLicenseExtendedV1 LoadForExtended(string id)
        {
            try
            {
                M_MOBACTKEY keyMobact = TrnModelKey.FromId<M_MOBACTKEY>(id, UnitOfWork.Encryptor);
                M_MOBACTEx mobactEx = M_MOBACTDB.LoadForExtended(keyMobact, UnitOfWork);

                TammMobileLicenseExtendedV1 item = null;

                if (mobactEx != null)
                    item = TammMobileLicenseV1MappingHelper.MapTammMobileLicenseExtendedV1(mobactEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TammMobileLicenseExtendedV1 UpdateForExtended(TammMobileLicenseExtendedV1 dto)
        {
            try
            {
                M_MOBACT m_mobact = TammMobileLicenseV1MappingHelper.MapTammMobileLicenseV1(dto, UnitOfWork.Context);

                m_mobact = M_MOBACTDB.Update(m_mobact, UnitOfWork);

                if (m_mobact == null)
                    return null;

                TammMobileLicenseExtendedV1 dtoUpdated = LoadForExtended(m_mobact.GetId(UnitOfWork.Encryptor));
                return dtoUpdated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<TammMobileLicenseExtendedV1> SearchForExtended(TammMobileLicenseV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                var filterSinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                var licenses = new List<TammMobileLicenseExtendedV1>();

                var mobactExItems = M_MOBACTDB.SearchForExtended(filterSinfo, settings.MaxItems, UnitOfWork);

                foreach (var mobactEx in mobactExItems)
                    licenses.Add(TammMobileLicenseV1MappingHelper.MapTammMobileLicenseExtendedV1(mobactEx, UnitOfWork.Context));

                return licenses;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public uint Count(string companyId, TrnEnumArrayFilter<TammMobileLicenseStatus> status)
        {
            try
            {
                var sinfoKey = TrnModelKey.FromId<SINFOKEY>(companyId, UnitOfWork.Context.Encryptor);

                var count = M_MOBACTDB.Count(sinfoKey, status, UnitOfWork);
                return count;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<TammMobileLicenseV1> Search(string wfmId, string deviceId = null, string activationKey = null, TrnEnumArrayFilter<TammMobileLicenseStatus> status = null)
        {
            try
            {
                var licenseItems = new List<TammMobileLicenseV1>();
                var wfmKey = WFMKEY.FromId(wfmId);

                var mobactItems = M_MOBACTDB.SearchForWfm(new TrnStringFilter(wfmKey.IDN), new TrnStringFilter(deviceId), new TrnStringFilter(activationKey), status, 0, UnitOfWork);

                foreach (var mobact in mobactItems)
                    licenseItems.Add(TammMobileLicenseV1MappingHelper.MapTammMobileLicenseV1(mobact, UnitOfWork.Context));

                return licenseItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TammMobileLicenseV1 CreateForWfm(string wfmId, TammMobileLicenseRequestV1 request, TammMobileLicenseStatus status, DateTime? expirationDate, byte[] activationKey)
        {
            try
            {
                WFMKEY wfmKey = WFMKEY.FromId(wfmId);

                var m_mobact = TammMobileLicenseV1MappingHelper.MapTammMobileLicenseV1(request, status, expirationDate, activationKey, wfmKey, UnitOfWork.Context);

                m_mobact = M_MOBACTDB.Create(m_mobact, UnitOfWork);

                TammMobileLicenseV1 dtoCreated = Load(m_mobact.GetId(UnitOfWork.Encryptor));
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TammMobileLicenseV1 Update(TammMobileLicenseV1 dto)
        {
            try
            {
                M_MOBACT m_mobact = TammMobileLicenseV1MappingHelper.MapTammMobileLicenseV1(dto, UnitOfWork.Context);

                m_mobact = M_MOBACTDB.Update(m_mobact, UnitOfWork);

                if (m_mobact == null)
                    return null;

                TammMobileLicenseV1 dtoUpdated = Load(m_mobact.GetId(UnitOfWork.Encryptor));
                return dtoUpdated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private TammMobileLicenseV1 Load(string id)
        {
            try
            {
                M_MOBACTKEY keyM_mobact = TrnModelKey.FromId<M_MOBACTKEY>(id, UnitOfWork.Encryptor);
                var m_mobactEx = M_MOBACTDB.LoadForExtended(keyM_mobact, UnitOfWork);

                TammMobileLicenseV1 item = null;

                if (m_mobactEx != null)
                    item = TammMobileLicenseV1MappingHelper.MapTammMobileLicenseV1(m_mobactEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int Delete(string id)
        {
            try
            {
                M_MOBACTKEY keyM_mobact = TrnModelKey.FromId<M_MOBACTKEY>(id, UnitOfWork.Encryptor);

                int affectedRows = M_MOBACTDB.Delete(keyM_mobact, UnitOfWork);
                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateExpiredLicenses(int maxItems)
        {
            try
            {
                var affectedItems = M_MOBACTDB.UpdateExpiredLicenses(maxItems, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int ReleaseExpiredLicenses(string companyId, uint tolleranceDays, int maxItems)
        {
            try
            {
                var keySinfo = TrnModelKey.FromId<SINFOKEY>(companyId, UnitOfWork.Encryptor);

                var affectedItems = M_MOBACTDB.ReleaseExpiredLicenses(keySinfo.IDN, tolleranceDays, maxItems, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public string ExtractCompanyId(string wfmId)
        {
            return TammMobileSettingV1MappingHelper.ExtractCompanyId(wfmId, UnitOfWork.Context);
        }
    }
}