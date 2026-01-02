using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredConnectedEquipments;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.RegisteredConnectedEquipments
{
    public class RegisteredConnectedEquipmentV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IRegisteredConnectedEquipmentV1Repository
    {
        public RegisteredConnectedEquipmentV1 Load(MdmServiceKind service, string id)
        {
            try
            {
                RegisteredConnectedEquipmentV1 item = null;

                MSEKEY keyMse = TrnModelKey.FromId<MSEKEY>(id, UnitOfWork.Encryptor);

                MSEEx mseEx = MSEDB.LoadforRegisteredConnectedEquipment(service, keyMse, UnitOfWork);

                if (mseEx != null)
                    item = RegisteredConnectedEquipmentV1MappingHelper.MapRegisteredConnectedEquipmentV1(mseEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<RegisteredConnectedEquipmentV1> Search(RegisteredConnectedEquipmentV1Constraints constraints, RegisteredConnectedEquipmentV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<RegisteredConnectedEquipmentV1> items = new List<RegisteredConnectedEquipmentV1>();

                var keyMse = new TrnModelKeyArrayFilter<MSEKEY>(filters.Id, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);
                var keyUte = new TrnModelKeyArrayFilter<UTEKEY>(filters.SupplyPointId, UnitOfWork.Encryptor);

                List<MSEEx> mseExItems = MSEDB.SearchforRegisteredConnectedEquipment(constraints.Service, keyMse, keySinfo, filters.CompanyDescription, filters.SerialNumber, filters.Description, filters.Kind, filters.PhoneNumber, filters.IsInstalledConnectedEquipment, keyUte, filters.SupplyPointCode, settings.MaxItems, UnitOfWork);

                foreach (MSEEx mseEx in mseExItems)
                    items.Add(RegisteredConnectedEquipmentV1MappingHelper.MapRegisteredConnectedEquipmentV1(mseEx, UnitOfWork.Context));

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
