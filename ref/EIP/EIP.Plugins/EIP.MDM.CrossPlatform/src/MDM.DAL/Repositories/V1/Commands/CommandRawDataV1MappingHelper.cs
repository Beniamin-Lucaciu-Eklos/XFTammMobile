using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_EPROCD;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands
{
    public static class CommandRawDataV1MappingHelper
    {
        public static InternalCommandRawDataV1 MapInternalCommandRawDataV1(M_EPROCD m_procd, ITrnContext context)
        {
            InternalCommandRawDataV1 dto = new InternalCommandRawDataV1();

            dto.HesTicket = m_procd.HESTKT;
            dto.HesTicketForGroup = m_procd.HESTKTGRP;
            dto.OutcomeContent = MapCommandOutcomeContentV1(m_procd.DATOR, context);
            dto.OutcomeDate = m_procd.DTOR;
            return dto;
        }


        public static M_EPROCD MapInternalCommandRawDataV1(InternalCommandRawDataV1 dto, ITrnContext context)
        {
            M_EPROCD m_procd = new M_EPROCD();
            m_procd.HESTKT = dto.HesTicket;
            m_procd.HESTKTGRP = dto.HesTicketForGroup;
            m_procd.DTOR = dto.OutcomeDate;
            m_procd.DATOR = MapCommandOutcomeContentV1(dto.OutcomeContent, context);
            return m_procd;
        }

        private static CommandOutcomeContentV1 MapCommandOutcomeContentV1(string dator, ITrnContext context)
        {
            return dator?.DeserializeJson<CommandOutcomeContentV1>(context);
        }

        private static string MapCommandOutcomeContentV1(CommandOutcomeContentV1 outcomeContent, ITrnContext context)
        {
            return outcomeContent?.TrySerializeAsJson(context);
        }
    }
}