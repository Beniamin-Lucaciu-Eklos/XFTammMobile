using SACObjects.Communications.Protocols;
using System;
using System.Collections.Generic;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Layers;

public static class PacketParser
{
    //TMBL [SAC_TM_CTR] to be completed
    public static TMSacStrategyResult ParseGetPacket(CtrPacket answerPacket, IDeviceModel model)
    {
        throw new NotImplementedException();
        //CtrBaseStrategy strategy = TMCtrHelper.GetStrategy(model);
        //TMSacStrategyResult sr = strategy.CreateStrategyResult();
        //strategy.ParseAnswer(answerPacket, sr);
        //return sr;
    }

    //TMBL [SAC_TM_CTR] to be completed
    public static TMSacStrategyResult ParseGetPacket(List<CtrPacket> answerPackets, IDeviceModel model)
    {
        throw new NotImplementedException();
        //CtrBaseStrategy strategy = TMCtrHelper.GetStrategy(model);
        //TMSacStrategyResult sr = strategy.CreateStrategyResult();
        //foreach (CtrPacket answerPacket in answerPackets)
        //    strategy.ParseAnswer(answerPacket, sr);
        //return sr;
    }

    //TMBL [SAC_TM_CTR] to be completed
    public static TMSacStrategyResult ParseIdentificationPackets(List<CtrPacket> answerPackets, IDeviceModel model)
    {
        if ((model.ProtocolVersion & ProtocolVersion.CTR_ANY_V2) != 0)
            return ParseIdentificationPacketsV2(answerPackets, model);
        else if ((model.ProtocolVersion & ProtocolVersion.CTR_ANY_V8) != 0)
            return ParseIdentificationPacketV8(answerPackets, model);
        else
            throw new ArgumentException("Unsupported ProtocolVersion '" + model.ProtocolVersion.ToString() + "'");
    }

    //TMBL [SAC_TM_CTR] to be completed
    private static TMSacStrategyResult ParseIdentificationPacketsV2(List<CtrPacket> answerPackets, IDeviceModel model)
    {
        throw new NotImplementedException();

        //CtrBaseStrategy strategy = TMCtrHelper.GetStrategy(model);
        //TMSacStrategyResult sr = strategy.CreateStrategyResult();

        //if (answerPackets.Count == 0)
        //    return null;

        //CtrPacket answPack = answerPackets[0];

        //CTRV2IdentifAnsw identifAnswer = new CTRV2IdentifAnsw(answPack.packetData);
        //sr.LastIdentificationAnswer = identifAnswer;

        //string pdr = StringByteHelper.ByteArrayToString(identifAnswer.getByPDRCopy()).Replace("\\s+", string.Empty);
        ////string serialNumber = System.Text.Encoding.ASCII.GetString(StringByteHelper.StripNonVisibleChar(identifAnswer.getMatricolaCopy()));

        //if (pdr.Trim().Length != 0)
        //    pdr = pdr.PadLeft(14, '0');
        //else
        //    pdr = "00000000000000";

        //strategy.ParseTable(answPack, sr);
        //sr.CODUTE = pdr;
        //return sr;
    }

    //TMBL [SAC_TM_CTR] to be completed
    private static TMSacStrategyResult ParseIdentificationPacketV8(List<CtrPacket> answerPackets, IDeviceModel model)
    {
        throw new NotImplementedException();
        //CtrBaseStrategy strategy = TMCtrHelper.GetStrategy(model);
        //TMSacStrategyResult sr = strategy.CreateStrategyResult();
        //string value = null;
        //if (answerPackets.Count == 0)
        //    return null;
        //CtrPacket answPack = answerPackets[0];

        //CTRV8IdentifAnsw identifAnswer = new CTRV8IdentifAnsw(answPack.packetData);
        //value = StringByteHelper.ByteArrayToString(identifAnswer.getByPDRCopy()).Replace("\\s+", string.Empty);
        //string matricola = System.Text.Encoding.ASCII.GetString(StringByteHelper.StripNonVisibleChar(identifAnswer.getMatricolaCopy()));
        //if (value.Trim().Length != 0)
        //    value = value.PadLeft(14, '0');
        //else
        //    value = "00000000000000";

        //sr.CODUTE = value;
        //strategy.ParseTable(answPack, sr);
        //return sr;
    }

    //TMBL [SAC_TM_CTR] to be completed
    public static TMSacStrategyResult ParseGetTraceCPacket(List<CtrPacket> answers, IDeviceModel model)
    {
        throw new NotImplementedException();
        //CtrBaseStrategy strategy = TMCtrHelper.GetStrategy(model);
        //TMSacStrategyResult sr = strategy.CreateStrategyResult();
        //foreach (CtrPacket answerPacket in answers)
        //    strategy.ParseTableTraceCAnyAux(answerPacket, sr);
        //return sr;
    }
}
