using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Meters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.KMTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MSEEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGMSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MTM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XLUT;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseMeters
{
    public class WarehouseMeterV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IWarehouseMeterV1Repository
    {
        public WarehouseMeterV1 Load(MdmServiceKind service, string id)
        {
            try
            {
                WarehouseMeterV1 item = null;

                MSEKEY keyMse = TrnModelKey.FromId<MSEKEY>(id, UnitOfWork.Encryptor);

                MSEEx mseEx = MSEDB.LoadWarehouseMeter(keyMse, UnitOfWork);

                if (mseEx != null)
                    item = WarehouseMeterV1MappingHelper.MapWarehouseMeterV1(mseEx, GetDictionaryPluginDefault(mseEx), UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<WarehouseMeterV1> Search(WarehouseMeterV1Constraints constraints, WarehouseMeterV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<WarehouseMeterV1> items = new List<WarehouseMeterV1>();

                var keyMse = new TrnModelKeyArrayFilter<MSEKEY>(filters.Id, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                List<MSEEx> mseExItems = MSEDB.SearchforWarehouseMeter(constraints.Service, keyMse, keySinfo, filters.CompanyDescription, filters.SerialNumber, filters.Description, filters.Kind, filters.Status,
                    WarehouseMeterV1MappingHelper.MapExternalMeterSizeClassToMeterSizeClass(filters.SizeClass), filters.Digits, null, filters.DeviceHesProtocolCode, filters.CommunicationParametersFirmwareVersion, filters.CommunicationParametersRemoteReadingId, filters.SimVoiceNumber, filters.SimBrand, settings.MaxItems, UnitOfWork);

                Dictionary<string, M_PLG> m_plgDefault = GetDictionaryPluginDefault(mseExItems);

                foreach (MSEEx mseEx in mseExItems)
                    items.Add(WarehouseMeterV1MappingHelper.MapWarehouseMeterV1(mseEx, m_plgDefault, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<MeterMainInfoV1> Search(string serialNumber, string remoteReadingId)
        {
            List<MeterMainInfoV1> items = new List<MeterMainInfoV1>();

            TrnStringArrayFilter serialNumberFilter = null;
            if (!serialNumber.IsNullOrWhiteSpace())
            {
                serialNumberFilter = new TrnStringArrayFilter(serialNumber);
                serialNumberFilter.Mode = TrnFilterMode.Equal;
            }

            TrnStringArrayFilter remoteReadingIdFilter = null;
            if (!remoteReadingId.IsNullOrWhiteSpace())
            {
                remoteReadingIdFilter = new TrnStringArrayFilter(remoteReadingId);
                remoteReadingIdFilter.Mode = TrnFilterMode.Equal;
            }

            List<MSE> mseItems = MSEDB.Search(null, serialNumberFilter, remoteReadingIdFilter, 0, UnitOfWork);

            foreach (MSE mse in mseItems)
                items.Add(SupplyPointMeterV1MappingHelper.MapMeterMainInfoV1(mse, UnitOfWork.Context));

            return items;
        }

        public WarehouseMeterV1 Create(MdmServiceKind service, WarehouseMeterV1 dto)
        {
            try
            {
                SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(dto.Company.Id, UnitOfWork.Context.Encryptor);
                UserCapabilities.ThrowIfCannotAccessByIdn(keySinfo.IDN);

                string ups = UnitOfWork.Context.UserNameOrApplicationName;
                DateTime upd = DateTime.Now;

                string prtCreate = GetProtocolCode(service, dto.HesProtocol?.Code);

                string ktmCreate = null;
                double? clmCreate = null;
                if (!string.IsNullOrWhiteSpace(dto.HesProtocol?.Code))
                {
                    if (service == MdmServiceKind.Electric)
                    {
                        ktmCreate = GetKTMByProtocol(dto.HesProtocol?.Code);
                    }
                    else
                    {

                        clmCreate = SupplyPointMeterV1MappingHelper.MapDoubleMdmSizeClassKind(dto.SizeClass);
                    }
                }

                MSE mse = WarehouseMeterV1MappingHelper.MapWarehouseMeterV1(dto, clmCreate, prtCreate, ktmCreate, ups, upd, UnitOfWork.Context);
                mse.IDN = keySinfo.IDN;

                UnitOfWork.Transactional(inTransaction =>
                {
                    MSEDB.Create(mse, UnitOfWork);

                    if (!dto.Plugin?.Id.IsNullOrEmpty() ?? false)
                        CreateMeterPlugin(dto.Plugin, mse);

                    WarehouseMeterV1 dtoCreated = Load(service, mse.GetId(UnitOfWork.Encryptor));
                    SavePlugin(dto, dtoCreated, mse);

                    M_MSEEXDB.CreateMissingRowsFromMSE(mse, UnitOfWork);
                    SaveSincroClock(dto, dtoCreated, mse);
                });

                WarehouseMeterV1 dtoCreated = Load(service, mse.GetId(UnitOfWork.Encryptor));
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public WarehouseMeterV1 Update(MdmServiceKind service, WarehouseMeterV1 dto)
        {
            try
            {
                SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(dto.Company.Id, UnitOfWork.Context.Encryptor);
                UserCapabilities.ThrowIfCannotAccessByIdn(keySinfo.IDN);

                string ups = UnitOfWork.Context.UserNameOrApplicationName;
                DateTime upd = DateTime.Now;

                WarehouseMeterV1 dtoSaved = Load(service, dto.Id);

                if (dtoSaved == null)
                    return null;

                MSEKEY keyMse = TrnModelKey.FromId<MSEKEY>(dto.Id, UnitOfWork.Encryptor);

                MSEEx mseEx = MSEDB.LoadRegisteredMeter(keyMse, UnitOfWork);

                MSE mse = MSEDB.Load(keyMse, UnitOfWork);

                string prtUpdate = mse.PRT;
                if (dtoSaved.HesProtocol?.Code != dto.HesProtocol?.Code)
                    prtUpdate = GetProtocolCode(service, dto.HesProtocol?.Code);

                double? clmUpdate = null;
                string ktmUpdate = (service == MdmServiceKind.Electric ? null : mse.KTM);

                if (dto.SizeClass.Value.HasValue)
                {
                    if (service == MdmServiceKind.Electric)
                    {
                        if (dtoSaved.HesProtocol?.Code == dto.HesProtocol?.Code)
                        {
                            ktmUpdate = mse.KTM;
                            clmUpdate = mse.CLM;
                        }
                        else
                        {
                            ktmUpdate = GetKTMByProtocol(dto.HesProtocol?.Code); //GetKTM(dto.SizeClass.Value.Value, prtUpdate);
                        }
                    }
                    else
                    {
                        if (dtoSaved.SizeClass.Value.HasValue && dtoSaved.SizeClass.Value.Value == dto.SizeClass.Value.Value)
                        {
                            ktmUpdate = mse.KTM;
                            clmUpdate = mse.CLM;
                        }
                        else
                        {
                            clmUpdate = SupplyPointMeterV1MappingHelper.MapDoubleMdmSizeClassKind(dto.SizeClass);
                        }
                    }
                }

                WarehouseMeterV1MappingHelper.MapWithBaseWarehouseMeterV1(mse, dto, clmUpdate, prtUpdate, ktmUpdate, ups, upd);

                MSE mseUpdated = MSEDB.Update(mse, UnitOfWork);

                if (mseUpdated == null)
                    return null;

                if (!mseEx.IDN.IsNullOrEmpty() && !mseEx.KMU.IsNullOrEmpty() && !mseEx.KUT.IsNullOrEmpty() && !mseEx.KSE.IsNullOrEmpty())
                {
                    MMU mmu = MMUDB.Load(new MMUKEY() { IDN = mseEx.IDN, KMU = mseEx.KMU }, UnitOfWork);

                    WarehouseMeterV1MappingHelper.MapWithBaseWarehouseMeterV1(mmu, dto, clmUpdate, prtUpdate, ktmUpdate, ups, upd);

                    MMU mmuUpdated = MMUDB.Update(mmu, UnitOfWork);

                    if (mmuUpdated == null)
                        return null;
                }

                SavePlugin(dto, dtoSaved, mse);
                SaveSincroClock(dto, dtoSaved, mse);

                if (dto.Sim.VoiceNumber != dtoSaved.Sim.VoiceNumber)
                {
                    var msekeySim = new MSEKEY() { IDN = mseEx.IDN, KSE = mseEx.SIM_KSE };

                    MSEDB.UpdateVoiceNumber(msekeySim, dto.Sim.VoiceNumber, mseUpdated.UPS, UnitOfWork);
                }

                WarehouseMeterV1 dtoUpdated = Load(service, mseEx.GetId(UnitOfWork.Encryptor));
                return dtoUpdated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public WarehouseMeterV1 UpdateForErpReti(MdmServiceKind service, WarehouseMeterV1 dto)
        {
            SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(dto.Company.Id, UnitOfWork.Context.Encryptor);
            UserCapabilities.ThrowIfCannotAccessByIdn(keySinfo.IDN);

            WarehouseMeterV1 dtoSaved = Load(service, dto.Id);

            if (dtoSaved == null)
                return null;

            MSEKEY keyMse = TrnModelKey.FromId<MSEKEY>(dto.Id, UnitOfWork.Encryptor);

            MSEEx mseEx = MSEDB.LoadRegisteredMeter(keyMse, UnitOfWork);

            MSE mse = MSEDB.Load(keyMse, UnitOfWork);

            SavePlugin(dto, dtoSaved, mse);
            SaveSincroClock(dto, dtoSaved, mse);

            WarehouseMeterV1 dtoUpdated = Load(service, mseEx.GetId(UnitOfWork.Encryptor));
            return dtoUpdated;
        }

        private void SavePlugin(WarehouseMeterV1 dto, WarehouseMeterV1 dtoSaved, MSE mse)
        {
            if (dto.Plugin.Id != dtoSaved.Plugin.Id)
            {
                M_PLGKEY keyPlgSaved = TrnModelKey.FromId<M_PLGKEY>(dtoSaved.Plugin.Id, UnitOfWork.Context.Encryptor);
                M_PLGMSE plgmseSaved = new M_PLGMSE() { IDN = mse.IDN, KPL = keyPlgSaved.KPL, KSE = mse.KSE };
                var deletedRowsCount = M_PLGMSEDB.Delete(plgmseSaved, UnitOfWork); // (!!) can be equal to 0

                CreateMeterPlugin(dto.Plugin, mse);
            }
        }

        private void SaveSincroClock(WarehouseMeterV1 dto, WarehouseMeterV1 dtoSaved, MSE mse)
        {
            if (dto.DisableClockSynchronization.HasValue && dto.DisableClockSynchronization != dtoSaved.DisableClockSynchronization)
            {
                M_MSEEXDB.UpdateSincroClock(mse, dto.DisableClockSynchronization.Value, UnitOfWork);
            }
        }

        public bool AllowedToDelete(string id)
        {
            try
            {
                MSEKEY keyMse = TrnModelKey.FromId<MSEKEY>(id, UnitOfWork.Context.Encryptor);

                List<MMU> mmuItems = MMUDB.Search(new TrnModelKeyArrayFilter<MSEKEY>(keyMse, UnitOfWork.Context.Encryptor), null, 0, UnitOfWork);

                if (mmuItems != null && mmuItems.Count > 0)
                    throw new OperationCanceledException("Denied to delete Meter");

                List<MMC> mmcItems = MMCDB.Search(new TrnModelKeyArrayFilter<MSEKEY>(keyMse, UnitOfWork.Context.Encryptor), null, 0, UnitOfWork);

                if (mmcItems != null && mmcItems.Count > 0)
                    throw new OperationCanceledException("Denied to delete Meter");

                //TODO: in the future check the M_ tables:  M_MSEHASH, M_LET, M_EVE, M_RDB, M_IDED, M__IDEDC, M_CMD, M_ALLM, ecc...

                return true;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return false;
            }
        }

        public int Delete(MdmServiceKind service, string id)
        {
            try
            {
                MSEKEY keyMse = TrnModelKey.FromId<MSEKEY>(id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keyMse.IDN);

                WarehouseMeterV1 dtoSaved = Load(service, id);
                M_PLGKEY keyPlgSaved = TrnModelKey.FromId<M_PLGKEY>(dtoSaved.Plugin.Id, UnitOfWork.Context.Encryptor);
                M_PLGMSE plgmseSaved = new M_PLGMSE() { IDN = keyMse.IDN, KPL = keyPlgSaved.KPL, KSE = keyMse.KSE };
                int count = M_PLGMSEDB.Delete(plgmseSaved, UnitOfWork); // (!!) can be equal to 0
              
                int affectedRows = MSEDB.Delete(keyMse, UnitOfWork);
                M_MSEEXDB.Delete(keyMse, UnitOfWork);
                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int DeleteForDataSet(MdmServiceKind service, List<string> idItems)
        {
            try
            {
                int affectedRows = 0;

                idItems.ForEach(id => affectedRows += Delete(service, id));

                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
        public string GetKTMByProtocol(string protocol)
        {
            TrnEnumArrayFilter<MdmServiceKind> services = new TrnEnumArrayFilter<MdmServiceKind>(MdmServiceKind.Electric);
            protocol = protocol.ToLower();

            MdmSizeClassKind internalSize = MdmSizeClassKind.Gme;
            if (protocol.Contains(MdmSizeClassKind.Gism.ToString().ToLower()))
            {
                internalSize = MdmSizeClassKind.Gism;
            }
            else if (protocol.Contains(MdmSizeClassKind.Gemis.ToString().ToLower()))
            {
                internalSize = MdmSizeClassKind.Gemis;
            }
            else if (protocol.Contains(MdmSizeClassKind.Gist.ToString().ToLower()))
            {
                internalSize = MdmSizeClassKind.Gist;
            }
            else if (protocol.Contains(MdmSizeClassKind.Getis.ToString().ToLower()))
            {
                internalSize = MdmSizeClassKind.Getis;
            }
            else if (protocol.Contains(MdmSizeClassKind.Giss.ToString().ToLower()))
            {
                internalSize = MdmSizeClassKind.Giss;
            }
            else if (protocol.Contains(MdmSizeClassKind.Gesis.ToString().ToLower()))
            {
                internalSize = MdmSizeClassKind.Gesis;
            }

            if (internalSize == MdmSizeClassKind.Gme)
            {
                TrnStringArrayFilter ttm = new TrnStringArrayFilter(internalSize.GetDbValue());
                List<MTM> mtmItems = MTMDB.Search(services, ttm, 1, UnitOfWork);
                return mtmItems[0].KTM;
            }
            else
            {
                TrnStringArrayFilter code = new TrnStringArrayFilter(internalSize.ToString().ToUpper());
                List<KMTEEx> kmteExItems = KMTEDB.Search(services, code, false, 1, UnitOfWork);
                return kmteExItems[0].KTM;
            }
        }
     
        private string GetProtocolCode(MdmServiceKind service, string hesProtocol)
        {
            TrnEnumArrayFilter<MdmServiceKind> services = new TrnEnumArrayFilter<MdmServiceKind>(service);

            TrnStringArrayFilter description = new TrnStringArrayFilter(hesProtocol);

            List<XLUT> xlutItems = XLUTDB.SearchForHesProtocolCode(services, description, false, 1, UnitOfWork);

            return xlutItems[0].KLU;
        }

        private Dictionary<string, M_PLG> GetDictionaryPluginDefault(MSEEx mseEx)
        {
            if (mseEx == null)
                return null;

            return GetDictionaryPluginDefault(mseEx.IDN);
        }

        private Dictionary<string, M_PLG> GetDictionaryPluginDefault(List<MSEEx> mseExItems)
        {
            if (mseExItems == null || mseExItems.Count == 0)
                return null;

            List<string> idnItems = mseExItems.Select(x => x.IDN).Distinct().ToList();

            return GetDictionaryPluginDefault(idnItems);
        }

        private Dictionary<string, M_PLG> GetDictionaryPluginDefault(List<string> idnItems)
        {
            Dictionary<string, M_PLG> m_plgDefault = new Dictionary<string, M_PLG>();

            foreach (string idn in idnItems)
                m_plgDefault.Add(idn, GetPluginDefault(idn));

            return m_plgDefault;
        }

        private Dictionary<string, M_PLG> GetDictionaryPluginDefault(string idn)
        {
            Dictionary<string, M_PLG> m_plgDefault = new Dictionary<string, M_PLG>();

            m_plgDefault.Add(idn, GetPluginDefault(idn));

            return m_plgDefault;
        }

        private M_PLG GetPluginDefault(string idn)
        {
            M_PLG m_plg = M_PLGDB.LoadPrimary(new SINFOKEY() { IDN = idn }, UnitOfWork);
            return m_plg;
        }

        private void CreateMeterPlugin(HesPluginMainInfoV1 dto, MSE mse)
        {
            /* Note: insert a new line in table PLGMSE if only if:
            1) selected plug-in exists
            2) the selected plugin belongs to the same company as the meter
            3) the selected plugin is different from the default plugin */
            M_PLGKEY keyPlgCreate = TrnModelKey.FromId<M_PLGKEY>(dto.Id, UnitOfWork.Context.Encryptor);

            M_PLG plgCreate = M_PLGDB.Load(keyPlgCreate, UnitOfWork);

            if (plgCreate != null) //1
            {
                if (mse.IDN == plgCreate.IDN) //2
                {
                    Dictionary<string, M_PLG> plgDic = GetDictionaryPluginDefault(mse.IDN);

                    M_PLG plgDefault = plgDic[mse.IDN];

                    if (!(plgDefault.IDN == plgCreate.IDN && plgDefault.KPL == plgCreate.KPL)) //3
                    {
                        M_PLGMSE m_plgmse = new M_PLGMSE() { IDN = mse.IDN, KPL = plgCreate.KPL, KSE = mse.KSE };
                        m_plgmse = M_PLGMSEDB.Create(m_plgmse, UnitOfWork);
                    }
                }
            }
        }
    }
}
