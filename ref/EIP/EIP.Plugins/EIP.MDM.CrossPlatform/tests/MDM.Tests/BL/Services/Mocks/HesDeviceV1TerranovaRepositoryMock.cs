using HesTerranova;
using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services.Mocks
{
    public class HesDeviceV1TerranovaRepositoryMock : HesDeviceV1TerranovaRepository
    {
        protected bool _generateError;

        public HesDeviceV1TerranovaRepositoryMock(string remoteAddress, IMdmUnitOfWork uow, bool generateError = false) : base(remoteAddress, uow)
        {
            _generateError = generateError;
        }

        public override CreaPDR2Response InvokeCreaPDR(CreaPDR2Request request)
        {
            return new CreaPDR2Response(Guid.NewGuid(), null, null);
        }

        public override AggiornaDatiPDR2Response InvokeAggiornaDatiPDR(AggiornaDatiPDR2Request request)
        {
            return new AggiornaDatiPDR2Response(true, null, null);
        }

        public override HesProtocolCodesUpdateOutcomeV1 SaveHesProtocolCodes(string disco, IEnumerable<string> protocolCodes)
        {
            var request = BuildHesProtocolCodeUpdateRequest(disco, protocolCodes);
            return new HesProtocolCodesUpdateOutcomeV1() { RawRequest = null, Result = !_generateError };
        }

        public override DeletePDRResponse InvokeDeletePDR(DeletePDRRequest request)
        {
            return new DeletePDRResponse(true, null);
        }
    }
}
