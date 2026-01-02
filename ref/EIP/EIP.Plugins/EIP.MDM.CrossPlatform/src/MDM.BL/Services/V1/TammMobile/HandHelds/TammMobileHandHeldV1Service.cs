using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HandHeld;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.HandHelds;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.TammMobile.HandHelds
{
    public class TammMobileHandHeldV1Service : MdmV1Service<IMdmUnitOfWork>, ITammMobileHandHeldV1Service
    {
        private readonly ITammMobileHandHeldV1Repository _repoTammMobileHandleHeld;

        public TammMobileHandHeldV1Service(ITammMobileHandHeldV1Repository repoTammMobileHandleHeld)
        {
            _repoTammMobileHandleHeld = repoTammMobileHandleHeld;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoTammMobileHandleHeld.UnitOfWork = UnitOfWork;
        }

        public TammMobileHandHeldV1 CreateHandHeldInfoByRequest(TammMobileLicenseRequestV1 request)
        {
            try
            {
                if (request == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Request);

                var hht = _repoTammMobileHandleHeld.Create(request);

                return hht;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TammMobileHandHeldV1 UpdateHandHeldInfoByRequest(ITammMobileHandHeldRequestV1 request)
        {
            try
            {
                TammMobileHandHeldV1 hht = null;

                if (!request.HandHeldId.IsNullOrWhiteSpace())
                {
                    hht = _repoTammMobileHandleHeld.Load(request.HandHeldId);
                    if (hht != null)
                    {
                        if (!request.ApplicationVersion.IsNullOrWhiteSpace())
                            hht.ApplicationVersion = request.ApplicationVersion;
                        if (request.HandHeldInfo != null)
                            hht.HandHeldDescription = request.HandHeldInfo.TrySerializeAsJson(UnitOfWork.Context);
                        if (request.Platform.HasValue)
                            hht.Platform = request.Platform.Value;

                        hht = _repoTammMobileHandleHeld.Update(hht);
                    }
                }

                return hht;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
