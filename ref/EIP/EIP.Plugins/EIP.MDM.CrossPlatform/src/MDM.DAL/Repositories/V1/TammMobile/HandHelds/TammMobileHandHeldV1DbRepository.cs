using System;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.HandHelds;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBLOG;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.HandHelds
{
    public class TammMobileHandHeldV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ITammMobileHandHeldV1Repository
    {
        public TammMobileHandHeldV1 Load(string id)
        {
            try
            {
                var key = M_MOBHHTKEY.FromId(id);

                var m_mobhht = M_MOBHHTDB.Load(key, UnitOfWork);

                if (m_mobhht == null)
                    return null;

                var item = TammMobileHandHeldV1MappingHelper.MapTammMobileHandHeldV1(m_mobhht, UnitOfWork.Context);
                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TammMobileHandHeldV1 Create(TammMobileLicenseRequestV1 licenseRequest)
        {
            try
            {
                var dto = TammMobileHandHeldV1MappingHelper.MapTammMobileHandHeldV1(licenseRequest, UnitOfWork.Context);

                var dtoCreated = Create(dto);
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TammMobileHandHeldV1 Create(TammMobileHandHeldV1 dto)
        {
            try
            {
                var m_mobhht = TammMobileHandHeldV1MappingHelper.MapTammMobileHandHeldV1(dto, UnitOfWork.Context);

                m_mobhht = M_MOBHHTDB.Create(m_mobhht, UnitOfWork);

                var dtoCreated = TammMobileHandHeldV1MappingHelper.MapTammMobileHandHeldV1(m_mobhht, UnitOfWork.Context);
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TammMobileHandHeldV1 Update(TammMobileHandHeldV1 dto)
        {
            try
            {
                var m_mobhht = TammMobileHandHeldV1MappingHelper.MapTammMobileHandHeldV1(dto, UnitOfWork.Context);

                m_mobhht = M_MOBHHTDB.Update(m_mobhht, UnitOfWork);

                if (m_mobhht == null)
                    return null;

                var dtoUpdated = TammMobileHandHeldV1MappingHelper.MapTammMobileHandHeldV1(m_mobhht, UnitOfWork.Context);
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