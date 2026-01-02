using Newtonsoft.Json;
using PersistentStore;
using SACObjects.Communications;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SACObjects.Communications.Strategies;
using System;
using System.Collections.Generic;
using System.Globalization;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Ctr.Layers;

public static class PacketBuilder
{
    private static int _p_ses = 0;

    //TMBL [SAC_TM_CTR] to be completed
    public static CtrPacket BuildIdentificationPacket(IDeviceModel model, byte[] puk)
    {
        throw new NotImplementedException();
        //CtrBaseStrategy strategy = TMCtrHelper.GetStrategy(model);
        //CtrPacket packet = strategy.BuildIdentificationPacket(puk);
        //return packet;
    }

    //TMBL [SAC_TM_CTR] to be completed
    public static CtrPacket BuildAuthenticationPacketForV2(IDeviceModel model,
                                                        byte[] puk,
                                                        CtrV2IdentifAnsw identifAnsw)
    {
        throw new NotImplementedException();
        //CtrBaseStrategy strategy = TMCtrHelper.GetStrategy(model);
        //CtrPacket packet = strategy.BuildAuthenticationPacket(puk, model.KeyGarante.ParseHexStringAsByteArray(), identifAnsw);
        //return packet;
    }

    //TMBL [SAC_TM_CTR] to be completed
    public static CtrPacket BuildGetRegisterPacket(IDeviceModel model, CtrObj objId)
    {
        throw new NotImplementedException();
        //CtrBaseStrategy strategy = TMCtrHelper.GetStrategy(model);
        //return strategy.BuildGetRegisterPacket(objId, 0, 0, model.User0Password);
    }

    //TMBL [SAC_TM_CTR] to be completed
    public static List<CtrPacket> BuildTracePackets(IDeviceModel model, CtrObj objId)
    {
        throw new NotImplementedException();
        //TraceCPeriod period = TraceCPeriod.Period1h;

        //List<CtrPacket> traceRequests = new List<CtrPacket>();
        //CtrBaseStrategy strategy = TM                                                       .GetStrategy(model);
        //traceRequests.AddRange(strategy.GetTableTraceCAnyAuxPackets(objId, 0, 1, model.User0Password, (byte)period));
        //return traceRequests;
    }

    //TMBL [SAC_TM_CTR] to be completed
    public static CtrPacket BuildEventSymbolicPacket()
    {
        throw new NotImplementedException();
        //CtrPacket packet = new CtrPacket();
        //packet.byFunct = Convert.ToByte('?');
        //packet.byStruct = (byte)CTRStruct.ArrayEV;
        //return packet;
    }

    //TMBL [SAC_TM_CTR] to be completed
    public static GeneralPacket BuildSetPacket(IDeviceModel model, CtrObj objId, byte[] value, bool isFirstSet, bool isLastSet)
    {
        return BuildSetPack(model, objId, value, isFirstSet, isLastSet, 0);
    }

    //TMBL [SAC_TM_CTR] to be completed
    public static GeneralPacket BuildSetPack(IDeviceModel model, CtrObj objId, byte[] value, bool isFirstSet, bool isLastSet, int qlfValue)
    {
        throw new NotImplementedException();
        //bool isEcor3 = model.Kind.ToString().StartsWith("MeterItaliaEcor3");
        //if (isEcor3 && objId == CtrObj.RifTelSAC2)
        //    objId = CtrObj.RifTelSAC4;

        //CtrBaseStrategy strategy = TMCtrHelper.GetStrategy(model);
        //int p_ses = GetP_SES(isFirstSet, isLastSet);
        //if (p_ses == 0x80 || p_ses == 0)
        //    _currentWDBforSet = GetNextWriteDataBlock();
        //if (strategy is CTRV8_Socket_Base_Rx_Strategy)
        //{
        //    CTRV8_Socket_Base_Rx_Strategy strategyV8 = strategy as CTRV8_Socket_Base_Rx_Strategy;
        //    CTRQ_WriteRegisterData wrd = strategyV8.PrepareWriteRegisterData(Convert.ToByte(p_ses & 0xff));

        //    wrd.byWDB = _currentWDBforSet;
        //    wrd.setObj(objId);

        //    if (qlfValue > 0)
        //        wrd.setObjQlf(qlfValue);

        //    for (int i = 0; i < value.Length; ++i)
        //        wrd.setWObjectsElementAtIndex(value[i], i + 3);

        //    DateTime validityDate = DateTime.Now;
        //    wrd.byDV = new byte[] { (byte)(validityDate.Year - 2000), (byte)validityDate.Month, (byte)validityDate.Day };
        //    wrd.byPASSW = model.User0Password;
        //    wrd.byNrObj = 1;
        //    return wrd;
        //}
        //else if (strategy is CTRV2_Socket_PF_Rx_Strategy)
        //{
        //    CTRV2_Socket_PF_Rx_Strategy strategyV2PF = strategy as CTRV2_Socket_PF_Rx_Strategy;
        //    CTRQV2_WriteRegisterData wrd = strategyV2PF.PrepareWriteRegisterData(Convert.ToByte(p_ses & 0xff));
        //    wrd.setObj(objId);

        //    for (int i = 0; i < value.Length; ++i)
        //        wrd.setWObjectsElementAtIndex(value[i], i + 3);

        //    wrd.byPASSW = model.User0Password;
        //    wrd.byNrObj = 1;
        //    return wrd;
        //}
        //else
        //    return null;
    }

    //TMBL [SAC_TM_CTR] to be completed
    public static List<CtrPacket> BuildExecPackets(IDeviceModel model, string value, CtrObj objId)
    {
        throw new NotImplementedException();
        //CtrBaseStrategy strategy = TMCtrHelper.GetStrategy(model);
        //List<CtrPacket> packets = null;

        //if ((model.ProtocolVersion & ProtocolVersion.CtrAnyV2) != 0)
        //{
        //    packets = BuildExecPacketsForV2(model, value, objId, strategy);
        //}
        //else if ((model.ProtocolVersion & ProtocolVersion.CtrAnyV8) != 0)
        //{
        //    packets = BuildExecPacketsForV8(model, value, objId, strategy);
        //}
        //else
        //    throw new NotImplementedException(model.ProtocolVersion.ToString());

        //return packets;
    }

    //TMBL [SAC_TM_CTR] to be completed
    private static int GetP_SES(bool isFirstSet, bool isLastSet)
    {
        if (isFirstSet && isLastSet)
            _p_ses = 0;
        if (isFirstSet == true && isLastSet == false)
            _p_ses = 128;
        if (isFirstSet == false && isLastSet == false)
            ++_p_ses;
        if (isFirstSet == false && isLastSet == true)
            _p_ses = ++_p_ses & 0x7F;
        return _p_ses;
    }

    //TMBL [SAC_TM_CTR] to be completed
    private static byte GetNextWriteDataBlock()
    {
        throw new NotImplementedException();
        //return WdbManager.Instance.GetNext();
    }

    //TMBL [SAC_TM_CTR] to be completed
    private static List<CtrPacket> BuildExecPacketsForV2(IDeviceModel model, string value, CtrObj objId, CtrBaseStrategy strategy)
    {
        throw new NotImplementedException();
        //List<CtrPacket> packets = new List<CtrPacket>();

        //byte[] pass = model.User0Password;
        //CTRV2_Socket_PF_Rx_Strategy strategyV2 = strategy as CTRV2_Socket_PF_Rx_Strategy;

        //switch (objId)
        //{
        //    case CtrObj.ClockLongFormat:
        //        {
        //            string[] values = value.Split(',');
        //            int stato = int.Parse(values[0], CultureInfo.InvariantCulture);
        //            int iValue = int.Parse(values[1], CultureInfo.InvariantCulture);
        //            packets.Add(strategyV2.GetAdjustClockPacket(0, stato, iValue, model.User0Password));
        //        }
        //        break;
        //    case CtrObj.ResetCodaEventi:
        //        packets.Add(strategyV2.GetResetNumeroEventiMetrologiciPacket(0, pass));
        //        break;
        //    case CtrObj.SetConfigurationStatus:
        //        ConfigurationChange cc = ConfigurationChange.DaManutenzioneANormale;
        //        if (!string.IsNullOrEmpty(value))
        //        {
        //            int intValue = int.Parse(value);
        //            switch (intValue)
        //            {
        //                case 1:
        //                    cc = ConfigurationChange.ValidaPrimaConfigurazione;
        //                    break;
        //                case 2:
        //                    cc = ConfigurationChange.DaNormaleAManutenzione;
        //                    break;
        //                case 3:
        //                    cc = ConfigurationChange.DaManutenzioneANormale;
        //                    break;
        //            }
        //        }
        //        packets.Add(strategyV2.GetSendConfigurationStatusPacket(0, pass, cc));
        //        break;
        //    case CtrObj.SostituzioneBatterieXpPf:
        //        InfoSostituzioneBatterie[] infoBattery = new InfoSostituzioneBatterie[4];
        //        string[] batteryInfoBlocks = value.Split('|');
        //        for (int iB = 0; iB < 4; ++iB)
        //        {
        //            string[] block = batteryInfoBlocks[iB].Split(';');
        //            infoBattery[iB] = new InfoSostituzioneBatterie(uint.Parse(block[1], CultureInfo.InvariantCulture), uint.Parse(block[0], CultureInfo.InvariantCulture));
        //        }
        //        packets.Add(strategyV2.GetCambioBatteriePacket(0, infoBattery, model.User0Password));
        //        break;
        //    case CtrObj.ForceCall:
        //        packets.Add(strategyV2.GetChiamataAlSacPacket(0, pass));
        //        break;
        //    case CtrObj.ResetDiagnosticaV2:
        //        packets.Add(strategyV2.GetResetDiagnosticaPacket(0, pass));
        //        break;
        //}

        //return packets;
    }

    //TMBL [SAC_TM_CTR] to be completed
    private static List<CtrPacket> BuildExecPacketsForV8(IDeviceModel model, string value, CtrObj objId, CtrBaseStrategy strategy)
    {
        throw new NotImplementedException();
        //List<CtrPacket> packets = new List<CtrPacket>();

        //byte[] pass = model.User0Password;
        //CTRV8_Socket_Base_Rx_Strategy strategyV8 = strategy as CTRV8_Socket_Base_Rx_Strategy;

        //switch (objId)
        //{
        //    case CtrObj.ClockLongFormat:
        //        {
        //            string[] values = value.Split(',');
        //            int stato = int.Parse(values[0], CultureInfo.InvariantCulture);
        //            int iValue = int.Parse(values[1], CultureInfo.InvariantCulture);
        //            packets.Add(strategyV8.GetAdjustClockPacket(0, stato, iValue, model.User0Password));
        //        }
        //        break;
        //    case CtrObj.ResetCodaEventi:
        //        packets.Add(strategyV8.GetDisattivaSigilloPacket(0, pass, Sigilli.EventRegisterReset));
        //        packets.Add(strategyV8.GetResetNumeroEventiMetrologiciPacket(0, pass));
        //        packets.Add(strategyV8.GetAttivaSigilloPacket(0, pass, Sigilli.EventRegisterReset));
        //        break;
        //    case CtrObj.SetConfigurationStatus:
        //        packets.Add(strategyV8.GetDisattivaSigilloPacket(0, pass, Sigilli.StateChange));
        //        ConfigurationChange cc = ConfigurationChange.DaManutenzioneANormale;
        //        if (!string.IsNullOrEmpty(value))
        //        {
        //            int intValue = int.Parse(value);
        //            switch (intValue)
        //            {
        //                case 1:
        //                    cc = ConfigurationChange.ValidaPrimaConfigurazione;
        //                    break;
        //                case 2:
        //                    cc = ConfigurationChange.DaNormaleAManutenzione;
        //                    break;
        //                case 3:
        //                    cc = ConfigurationChange.DaManutenzioneANormale;
        //                    break;
        //            }
        //        }
        //        packets.Add(strategyV8.GetSendConfigurationStatusPacket(0, pass, cc));
        //        packets.Add(strategyV8.GetAttivaSigilloPacket(0, pass, Sigilli.StateChange));
        //        break;
        //    case CtrObj.ForceCall:
        //        packets.Add(strategyV8.GetChiamataAlSacPacket(0, pass));
        //        break;
        //    case CtrObj.SostituzioneBatterie:
        //        InfoSostituzioneBatterie[] infoBattery = new InfoSostituzioneBatterie[4];
        //        string[] batteryInfoBlocks = value.Split('|');
        //        for (int iB = 0; iB < 4; ++iB)
        //        {
        //            string[] block = batteryInfoBlocks[iB].Split(';');
        //            infoBattery[iB] = new InfoSostituzioneBatterie(uint.Parse(block[1], CultureInfo.InvariantCulture), uint.Parse(block[0], CultureInfo.InvariantCulture));
        //        }
        //        packets.Add(strategyV8.GetCambioBatteriePacket(0, infoBattery, model.User0Password));
        //        break;
        //    case CtrObj.FiotecFSostSens:
        //        packets.Add(strategyV8.GetSostSensPacket(0, model.User0Password));
        //        break;
        //    case CtrObj.ValveCommand:
        //        ParametriComandoValvola par = JsonConvert.DeserializeObject<ParametriComandoValvola>(value);
        //        packets.Add(strategyV8.getValveCommandPacket(0, par, model.User0Password));
        //        break;
        //    default:
        //        //throw new exception
        //        break;
        //}

        //return packets;
    }

    //TMBL [SAC_TM_CTR] to be completed
    public static CtrPacket BuildBloccaSigilloPacket(IDeviceModel model, Sigilli sigillo)
    {
        throw new NotImplementedException();
        //CtrBaseStrategy strategy = TMCtrHelper.GetStrategy(model);
        //return strategy.GetAttivaSigilloPacket(model, sigillo);
    }

    //TMBL [SAC_TM_CTR] to be completed
    public static CtrPacket BuildSbloccaSigilloPacket(IDeviceModel model, Sigilli sigillo)
    {
        throw new NotImplementedException();
        //CtrBaseStrategy strategy = TMCtrHelper.GetStrategy(model);
        //return strategy.GetDisattivaSigilloPacket(model, sigillo);
    }
}
