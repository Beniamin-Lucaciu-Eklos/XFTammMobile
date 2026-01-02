using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGNOPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.WFM;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Operators
{
    public class OperatorV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IOperatorV1Repository
    {
        public OperatorV1 Load(string id)
        {
            try
            {
                OPEKEY keyOpe = TrnModelKey.FromId<OPEKEY>(id, UnitOfWork.Encryptor);
                OPEEx opeEx = OPEDB.LoadExtended(keyOpe, UnitOfWork);
                OperatorV1 item = OperatorV1MappingHelper.MapOperatorV1FromOPEEx(opeEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<OperatorV1> Search(OperatorV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new OperatorV1Filters();

                var keyOpe = new TrnModelKeyArrayFilter<OPEKEY>(filters.Id, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                TrnStringFilter idhFilter = null;

                if (filters.CompanyProfileId.IsApplicable())
                {
                    var keySinfoc = SINFOCKEY.FromId<SINFOCKEY>(filters.CompanyProfileId.Value, UnitOfWork.Encryptor);
                    idhFilter = new TrnStringFilter(keySinfoc.IDH);
                }

                List<OperatorV1> items = new List<OperatorV1>();

                List<OPEEx> opeExItems = OPEDB.Search(keyOpe, filters.Description, idhFilter, null, keySinfo, filters.CompanyDescription, null, filters.SwProfileId, filters.SmartMeteringEnabledServices, filters.SmartGridEnabledServices, filters.SmartThingsEnabledServices, filters.SmartLightingEnabledServices, filters.SmartNetworkEnabledServices, settings.MaxItems, UnitOfWork);

                foreach (OPEEx opeEx in opeExItems)
                    items.Add(OperatorV1MappingHelper.MapOperatorV1FromOPEEx(opeEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<OperatorV1> SearchForWfm(string wfmId)
        {
            try
            {
                List<OperatorV1> items = new List<OperatorV1>();
                WFMKEY keyOpe = WFMKEY.FromId(wfmId);
                List<OPEEx> opeExItems = OPEDB.Search(null, null, new TrnStringFilter(keyOpe.IDH), null, null, null, null, null, null, null, null, null, null, 0, UnitOfWork);

                foreach (OPEEx opeEx in opeExItems)
                    items.Add(OperatorV1MappingHelper.MapOperatorV1FromOPEEx(opeEx, UnitOfWork.Context));

                items = items?.DistinctBy(x => x.Id).ToList();

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<OperatorV1> SearchByUser(string userId)
        {
            try
            {
                LGNKEY keyLgn = TrnModelKey.FromId<LGNKEY>(userId, UnitOfWork.Encryptor);

                List<OperatorV1> items = new List<OperatorV1>();

                List<OPEEx> opeExItems = OPEDB.Search(null, null, new TrnStringFilter(keyLgn.IDH), new TrnStringFilter(keyLgn.KLGN), null, null, null, null, null, null, null, null, null, 0, UnitOfWork);
                foreach (OPEEx opeEx in opeExItems)
                    items.Add(OperatorV1MappingHelper.MapOperatorV1FromOPEEx(opeEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public OperatorV1 Create(OperatorV1 dto)
        {
            try
            {
                SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(dto.Company.Id, UnitOfWork.Encryptor);

                OPE ope = OperatorV1MappingHelper.MapOperatorV1(dto, UnitOfWork.Context);
                ope.IDN = keySinfo.IDN;

                ope = OPEDB.Create(ope, UnitOfWork);

                OperatorV1 dtoCreated = Load(ope.GetId(UnitOfWork.Encryptor));
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void LinkToUser(string operatorId, string userId)
        {
            try
            {
                var keyLgn = TrnModelKey.FromId<LGNKEY>(userId, UnitOfWork.Encryptor);
                var keyOpe = TrnModelKey.FromId<OPEKEY>(operatorId, UnitOfWork.Encryptor);

                LGNOPE lgnOpe = new LGNOPE()
                {
                    IDH = keyLgn.IDH,
                    KLGN = keyLgn.KLGN,
                    IDN = keyOpe.IDN,
                    KOP = keyOpe.KOP
                };

                LGNOPEDB.Create(lgnOpe, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public OperatorV1 Update(OperatorV1 dto)
        {
            try
            {
                OPE ope = OperatorV1MappingHelper.MapOperatorV1(dto, UnitOfWork.Context);

                ope = OPEDB.Update(ope, UnitOfWork);

                if (ope == null)
                    return null;

                OperatorV1 dtoUpdated = Load(ope.GetId(UnitOfWork.Encryptor));
                return dtoUpdated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public OperatorV1 Update(string id, string description, string swProfileId, IEnumerable<MdmServiceKind> smartMeteringEnabledServices, IEnumerable<MdmServiceKind> smartGridEnabledServices, IEnumerable<MdmServiceKind> smartThingsEnabledServices, IEnumerable<MdmServiceKind> smartLightingEnabledServices, IEnumerable<MdmServiceKind> smartNetworkEnabledServices)
        {
            try
            {
                OPEKEY keyOpe = TrnModelKey.FromId<OPEKEY>(id, UnitOfWork.Context.Encryptor);
                OPCKEY keyOpc = TrnModelKey.FromId<OPCKEY>(swProfileId, UnitOfWork.Context.Encryptor);

                OPE ope = new OPE()
                {
                    IDN = keyOpe.IDN,
                    KOP = keyOpe.KOP,
                    DOP = description,
                    KOCW = keyOpc.KOC
                };

                OPEHelper.SetEnabledServices(ope, MdmEnvironmentKind.SmartMetering, smartMeteringEnabledServices, UnitOfWork.Context);
                OPEHelper.SetEnabledServices(ope, MdmEnvironmentKind.SmartGrid, smartGridEnabledServices, UnitOfWork.Context);
                OPEHelper.SetEnabledServices(ope, MdmEnvironmentKind.SmartThings, smartThingsEnabledServices, UnitOfWork.Context);
                OPEHelper.SetEnabledServices(ope, MdmEnvironmentKind.SmartLighting, smartLightingEnabledServices, UnitOfWork.Context);
                OPEHelper.SetEnabledServices(ope, MdmEnvironmentKind.SmartNetwork, smartNetworkEnabledServices, UnitOfWork.Context);

                int affectedRows = OPEDB.Update(ope, ope.DOP, ope.KOCW, ope.LKS, ope.LKSSG, ope.LKSST, ope.LKSSL, ope.LKSSN, UnitOfWork);
                if (affectedRows != 1)
                    return null;

                OperatorV1 dtoUpdated = Load(id);
                return dtoUpdated;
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
                OPEKEY keyOpe = TrnModelKey.FromId<OPEKEY>(id, UnitOfWork.Encryptor);

                int affectedRows = OPEDB.Delete(keyOpe, UnitOfWork);
                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public string ExtractCompanyId(string id)
        {
            try
            {
                OPEKEY keyOpe = TrnModelKey.FromId<OPEKEY>(id, UnitOfWork.Encryptor);

                return new SINFOKEY { IDN = keyOpe.IDN }.GetId(UnitOfWork.Encryptor);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}