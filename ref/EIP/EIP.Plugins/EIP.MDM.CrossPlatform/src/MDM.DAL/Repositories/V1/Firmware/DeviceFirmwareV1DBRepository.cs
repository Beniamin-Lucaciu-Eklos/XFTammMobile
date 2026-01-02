using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_FRMW;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGFRMW;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceFirmware
{
    public class DeviceFirmwareV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IDeviceFirmwareV1Repository
    {
        private static readonly List<string> SupportedCodes = new List<string>() { M_FRMWKEY.Code };

        public bool IsCodeSupported(string code)
        {
            return SupportedCodes.Contains(code);
        }

        public InternalDeviceFirmwareV1 Load(string id)
        {
            try
            {
                InternalDeviceFirmwareV1 item = null;

                M_FRMWKEY key = M_FRMWKEY.FromId<M_FRMWKEY>(id, UnitOfWork.Encryptor);

                M_FRMW frmw = M_FRMWDB.Load(key, UnitOfWork);

                if (frmw == null)
                    return null;

                item = DeviceFirmwareV1MappingHelper.MapInternalDeviceFirmwareV1(frmw, UnitOfWork.Context);
                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public DeviceFirmwareInfoV1 LoadforExtended(string id)
        {
            try
            {
                DeviceFirmwareInfoV1 item = null;

                M_FRMWKEY key = TrnModelKey.FromId<M_FRMWKEY>(id, UnitOfWork.Encryptor);

                M_FRMWEx frmwEx = M_FRMWDB.LoadforExtended(key, UnitOfWork);

                if (frmwEx != null)
                    item = DeviceFirmwareV1MappingHelper.MapDeviceFirmwareInfoV1(frmwEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalDeviceFirmwareV1> Search(TrnStringFilter filename, TrnStringArrayFilter companyId, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<InternalDeviceFirmwareV1> items = new List<InternalDeviceFirmwareV1>();

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(companyId, UnitOfWork.Encryptor);

                List<M_FRMW> frmwList = M_FRMWDB.Search(null, filename, keySinfo, settings.MaxItems, UnitOfWork);

                foreach (M_FRMW frmw in frmwList)
                    items.Add(DeviceFirmwareV1MappingHelper.MapInternalDeviceFirmwareV1(frmw, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<DeviceFirmwareInfoV1> SearchforExtended(DeviceFirmwareInfoV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new DeviceFirmwareInfoV1Filters();

                List<DeviceFirmwareInfoV1> items = new List<DeviceFirmwareInfoV1>();

                var key = new TrnModelKeyArrayFilter<M_FRMWKEY>(filters.Id, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                List<M_FRMWEx> frmwExList = M_FRMWDB.SearchforExtended(key, filters.FileName, keySinfo, filters.CompanyDescription, filters.Description, filters.AdditionalInfo, filters.ContentId, filters.Status, filters.HesProtocolCode, filters.Service, settings.MaxItems, UnitOfWork);

                foreach (M_FRMWEx frmwEx in frmwExList)
                    items.Add(DeviceFirmwareV1MappingHelper.MapDeviceFirmwareInfoV1(frmwEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public DeviceFirmwareInfoV1 Create(DeviceFirmwareV1 dto, string fileName, byte[] content, List<InternalHesPluginV1> plugins)
        {
            try
            {
                SINFOKEY keySinfo = SINFOKEY.FromId<SINFOKEY>(dto.Company.Id, UnitOfWork.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keySinfo.IDN);

                M_FRMW frmw = DeviceFirmwareV1MappingHelper.MapDeviceFirmwareV1(dto, fileName, content, UnitOfWork.Context);
                frmw.FST = MdmDeviceFirmwareStatus.Enabled;
                frmw.UPS = UnitOfWork.Context.UserNameOrApplicationName;
                DateTime dtNow = DateTime.Now;
                frmw.UCD = dtNow;
                frmw.UPD = dtNow;

                plugins.ForEach(plg =>
                {
                    M_PLGKEY key = M_PLGKEY.FromId<M_PLGKEY>(plg.Id, UnitOfWork.Context.Encryptor);
                    M_PLGFRMWDB.Create(new M_PLGFRMW() { IDN = key.IDN, KPL = key.KPL, FLN = frmw.FLN }, UnitOfWork);
                });

                M_FRMW frmwCreated = M_FRMWDB.Create(frmw, UnitOfWork);

                if (frmwCreated == null)
                    return null;

                var dtoCreated = LoadforExtended(frmwCreated.GetId(UnitOfWork.Encryptor));
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public DeviceFirmwareInfoV1 UpdateFirmwareInfo(DeviceFirmwareEditV1 dto)
        {
            try
            {
                M_FRMWKEY key = TrnModelKey.FromId<M_FRMWKEY>(dto.Id, UnitOfWork.Encryptor);
                M_FRMW frmwSaved = M_FRMWDB.Load(key, UnitOfWork);

                if (frmwSaved == null)
                    return null;

                M_FRMW frmw = DeviceFirmwareV1MappingHelper.MapDeviceFirmwareEditV1(dto, UnitOfWork.Context);
                frmw.UPS = UnitOfWork.Context.UserNameOrApplicationName;
                DateTime dtNow = DateTime.Now;
                frmw.UCD = dtNow;
                frmw.UPD = dtNow;
                // Note: I can't cancel an update in progress
                frmw.FHD = frmwSaved.FHD ? true : (frmw.PRT != frmwSaved.PRT || (frmw.INFO != frmwSaved.INFO));

                M_FRMW frmwUpdated = M_FRMWDB.UpdateforDeviceFirmwareEdit(frmw, UnitOfWork);

                if (frmwUpdated == null)
                    return null;

                var dtoUpdated = LoadforExtended(frmwUpdated.GetId(UnitOfWork.Encryptor));
                return dtoUpdated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public DeviceFirmwareInfoV1 UpdateStatus(string id, MdmDeviceFirmwareStatus status)
        {
            try
            {
                M_FRMWKEY key = TrnModelKey.FromId<M_FRMWKEY>(id, UnitOfWork.Encryptor);

                M_FRMW frmw = new M_FRMW()
                {
                    IDN = key.IDN,
                    FLN = key.FLN,
                    FST = status,
                    UPS = UnitOfWork.Context.UserNameOrApplicationName,
                    UPD = DateTime.Now,
                };

                M_FRMW frmwUpdated = M_FRMWDB.UpdateStatus(frmw, UnitOfWork);

                if (frmwUpdated == null)
                    return null;

                var dtoUpdated = LoadforExtended(frmwUpdated.GetId(UnitOfWork.Encryptor));
                return dtoUpdated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalHesPluginV1> SearchPluginByFirmware(string companyId, string fileName)
        {
            List<InternalHesPluginV1> items = new List<InternalHesPluginV1>();

            List<M_PLG> m_plgs = M_PLGDB.SearchByFirmware(companyId, fileName, UnitOfWork);

            foreach (M_PLG m_plg in m_plgs)
                items.Add(HesPluginV1MappingHelper.MapInternalHesPluginV1(m_plg, UnitOfWork.Context));

            return items;
        }

        public InternalDeviceFirmwareV1 UpdateFirmwareInfoAfterSinglePluginAlignment(InternalDeviceFirmwareV1 firmware, DateTime dateTime, InternalHesPluginMainInfoV1 plugin)
        {
            try
            {
                M_FRMWKEY keyFrmw = TrnModelKey.FromId<M_FRMWKEY>(firmware.Id, UnitOfWork.Context.Encryptor);
                M_PLGKEY keyPlg = TrnModelKey.FromId<M_PLGKEY>(plugin.Id, UnitOfWork.Context.Encryptor);

                M_PLGFRMW plgFrmw = new M_PLGFRMW();
                plgFrmw.IDN = keyPlg.IDN;
                plgFrmw.KPL = keyPlg.KPL;
                plgFrmw.FLN = keyFrmw.FLN;
                plgFrmw.UHD = dateTime;

                M_PLGFRMW plgFrmwUpdated = M_PLGFRMWDB.UpdateforHesAlignment(plgFrmw, UnitOfWork);

                if (plgFrmwUpdated == null)
                    return null;

                return firmware;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateFirmwareInfoAfterCompletedPluginAlignment(string id, DateTime alignmentDate)
        {
            try
            {
                M_FRMWKEY key = M_FRMWKEY.FromId<M_FRMWKEY>(id, UnitOfWork.Context.Encryptor);

                M_FRMW_ALIGN_INFO frmwAlignmentInfo = new M_FRMW_ALIGN_INFO()
                {
                    IDN = key.IDN,
                    FLN = key.FLN,
                    UHD = alignmentDate
                };

                var affectedRows = M_FRMWDB.UpdateAfterHesAlignment(frmwAlignmentInfo, UnitOfWork);
                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        /// <summary>
        /// Marks items to align
        /// </summary>
        /// <param name="marker">Processing marker</param>
        /// <returns>Marked items</returns>
        public List<InternalDeviceFirmwareV1> MarkToAlign(string marker, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<InternalDeviceFirmwareV1> items = new List<InternalDeviceFirmwareV1>();

                List<M_FRMW> frmwItems = M_FRMWDB.MarkToAlign(marker, settings.MaxItems, UnitOfWork);

                foreach (M_FRMW frmw in frmwItems)
                    items.Add(DeviceFirmwareV1MappingHelper.MapInternalDeviceFirmwareV1(frmw, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        /// <summary>
        /// Remove processing mark. Do not calling Update and do not re-load item from DataBase to be as fast as possible
        /// </summary>
        /// <returns>Number of affected items</returns>
        public int Unmark(List<string> markers)
        {
            try
            {
                int affectedItems = M_FRMWDB.Unmark(markers, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        /// <summary>
        /// Remove for items with mark older than the cleanupMarker
        /// </summary>
        /// <returns>Number of affected items</returns>
        public int UnmarkForCleanup(string cleanupMarker)
        {
            try
            {
                int affectedItems = M_FRMWDB.UnmarkForCleanup(cleanupMarker, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
