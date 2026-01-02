using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGMOH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwMassiveOperation
{
    public partial class SwMassiveOperationV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ISwMassiveOperationV1Repository
    {
        private static readonly List<string> SupportedCodes = new List<string>() { LGMOHKEY.Code };

        public bool IsCodeSupported(string code)
        {
            return SupportedCodes.Contains(code);
        }

        public SwMassiveOperationV1 Load(string id)
        {
            try
            {
                LGMOHKEY key = TrnModelKey.FromId<LGMOHKEY>(id, UnitOfWork.Encryptor);
                LGMOH lgmoh = LGMOHDB.Load(key, UnitOfWork);

                SwMassiveOperationV1 item = null;

                if (lgmoh != null)
                    item = SwMassiveOperationV1MappingHelper.MapSwMassiveOperationV1(lgmoh, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalSwMassiveOperationInfoV1 InternalLoad(string id)
        {
            try
            {
                LGMOHKEY key = TrnModelKey.FromId<LGMOHKEY>(id, UnitOfWork.Encryptor);
                LGMOH lgmoh = LGMOHDB.Load(key, UnitOfWork);

                InternalSwMassiveOperationInfoV1 item = null;

                if (lgmoh != null)
                    item = SwMassiveOperationV1MappingHelper.MapInternalSwMassiveOperationV1(lgmoh, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SwMassiveOperationV1> Search(SwMassiveOperationV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<SwMassiveOperationV1> items = new List<SwMassiveOperationV1>();
                var key = new TrnModelKeyArrayFilter<LGMOHKEY>(filters.Id, UnitOfWork.Encryptor);
                List<LGMOH> lgmohs = LGMOHDB.Search(UserCapabilities.Idh, UserCapabilities.Klgn, key, filters.Kind, filters.RequestTimestamp, filters.DataCode, filters.Target, filters.Status, filters.Elapsed, filters.HasAttachment, settings.MaxItems, UnitOfWork);

                foreach (LGMOH lgmoh in lgmohs)
                    items.Add(SwMassiveOperationV1MappingHelper.MapSwMassiveOperationV1(lgmoh, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalSwMassiveOperationInfoV1> InternalSearch(string userId, TrnEnumArrayFilter<TrnOperationStatus> status, int maxItems)
        {
            try
            {
                List<InternalSwMassiveOperationInfoV1> items = new List<InternalSwMassiveOperationInfoV1>();

                LGNKEY keyLgn = TrnModelKey.FromId<LGNKEY>(userId, UnitOfWork.Encryptor);

                List<LGMOH> lgmohs = LGMOHDB.Search(keyLgn.IDH, keyLgn.KLGN, status, maxItems, UnitOfWork);
                foreach (LGMOH lgmoh in lgmohs)
                    items.Add(SwMassiveOperationV1MappingHelper.MapInternalSwMassiveOperationV1(lgmoh, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalSwMassiveOperationInfoV1 Create(InternalSwMassiveOperationInfoV1 dto)
        {
            try
            {
                LGMOH lgmoh = SwMassiveOperationV1MappingHelper.MapInternalSwMassiveOperationV1(dto, UnitOfWork.Context);

                lgmoh = LGMOHDB.Create(lgmoh, UnitOfWork);

                InternalSwMassiveOperationInfoV1 createdItem = SwMassiveOperationV1MappingHelper.MapInternalSwMassiveOperationV1(lgmoh, UnitOfWork.Context);
                return createdItem;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalSwMassiveOperationInfoV1 Update(InternalSwMassiveOperationInfoV1 dto)
        {
            try
            {
                LGMOH lgmoh = SwMassiveOperationV1MappingHelper.MapInternalSwMassiveOperationV1(dto, UnitOfWork.Context);
                LGMOHKEY key = new LGMOHKEY() { IDH = lgmoh.IDH, KLGN = lgmoh.KLGN, DTC = lgmoh.DTC };

                lgmoh = LGMOHDB.Update(key, lgmoh, UnitOfWork);

                if (lgmoh == null)
                    return null;

                InternalSwMassiveOperationInfoV1 dtoUpdated = SwMassiveOperationV1MappingHelper.MapInternalSwMassiveOperationV1(lgmoh, UnitOfWork.Context);
                return dtoUpdated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}