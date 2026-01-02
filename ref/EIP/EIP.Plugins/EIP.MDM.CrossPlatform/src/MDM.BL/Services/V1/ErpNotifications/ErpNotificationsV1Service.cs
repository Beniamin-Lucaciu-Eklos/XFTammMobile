using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaReadings;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.ErpNotifications
{
    public partial class ErpNotificationsV1Service : MdmV1Service<IMdmUnitOfWork>, IErpNotificationsV1Service
    {
        private readonly IErpNotificationV1Repository _repoErpNotifications;
        private readonly ITerranovaReadingsV1Repository _repoTerranovaReadings;

        public ErpNotificationsV1Service(IErpNotificationV1Repository repoErpNotifications, ITerranovaReadingsV1Repository repoTerranovaReadings)
        {
            _repoErpNotifications = repoErpNotifications;
            _repoTerranovaReadings = repoTerranovaReadings;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoErpNotifications.UnitOfWork = UnitOfWork;
            _repoTerranovaReadings.UnitOfWork = UnitOfWork;
        }

        public ErpNotificationMainInfoV1 Create(ErpNotificationRequestV1 request)
        {
            try
            {
                Validate(request);

                var createdItem = _repoErpNotifications.Create(request);
                return createdItem;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void Validate(ErpNotificationRequestV1 request)
        {
            if (request == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ErpNotificationRequest);

            if (request.Code.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Code);

            if (!request.Code.IsKnownErpNotificationCode())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Code.ToKvp(request.Code));

            if (request.CompanyId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

            if (request.Raw.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Raw);
        }
    }
}