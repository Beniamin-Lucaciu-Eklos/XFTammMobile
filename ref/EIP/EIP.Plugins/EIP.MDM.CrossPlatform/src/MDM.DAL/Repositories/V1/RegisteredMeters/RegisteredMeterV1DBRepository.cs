using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredMeters;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseMeters;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.RegisteredMeters
{
    public class RegisteredMeterV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IRegisteredMeterV1Repository
    {
        public RegisteredMeterV1 Load(MdmServiceKind service, string id)
        {
            try
            {
                RegisteredMeterV1 item = null;

                MSEKEY keyMse = TrnModelKey.FromId<MSEKEY>(id, UnitOfWork.Encryptor);

                MSEEx mseEx = MSEDB.LoadRegisteredMeter(keyMse, UnitOfWork);

                if (mseEx != null)
                    item = RegisteredMeterV1MappingHelper.MapRegisteredMeterV1(mseEx, GetDictionaryPluginDefault(mseEx), UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<RegisteredMeterV1> Search(MdmServiceKind service, RegisteredMeterV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<RegisteredMeterV1> items = new List<RegisteredMeterV1>();

                var keyMse = new TrnModelKeyArrayFilter<MSEKEY>(filters.Id, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);
                var keyUte = new TrnModelKeyArrayFilter<UTEKEY>(filters.SupplyPointId, UnitOfWork.Encryptor);

                List<MSEEx> mseExItems = MSEDB.SearchforRegisteredMeter(service, keyMse, keySinfo, filters.CompanyDescription, filters.SerialNumber, filters.Description, filters.Kind, filters.Status, WarehouseMeterV1MappingHelper.MapExternalMeterSizeClassToMeterSizeClass(filters.SizeClass), filters.InstallationDate, filters.Digits, null, filters.DeviceHesProtocolCode, filters.CommunicationParametersFirmwareVersion, filters.CommunicationParametersRemoteReadingId, filters.SimVoiceNumber, filters.SimBrand, filters.ConnectedEquipmentSerialNumber, filters.ConnectedEquipmentKind, filters.IsInstalledMeter, keyUte, filters.SupplyPointCode, settings.MaxItems, UnitOfWork);

                Dictionary<string, M_PLG> m_plgDefault = GetDictionaryPluginDefault(mseExItems);

                foreach (MSEEx mseEx in mseExItems)
                    items.Add(RegisteredMeterV1MappingHelper.MapRegisteredMeterV1(mseEx, m_plgDefault, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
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
    }
}
