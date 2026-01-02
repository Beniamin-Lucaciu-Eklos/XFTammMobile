using PersistentStore;
using SACObjects.Communications.Protocols;
using SACObjects.Communications.Strategies;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Devices;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Comm.Ctr;

public class CtrWriteTask : TrnTask<List<CtrDeviceField>>
{
    protected ICtrLayer _ctrLayer;

    public CtrWriteTask(ICtrLayer ctrLayer, List<CtrDeviceField> attributes, CancellationToken cancellationToken, ITrnLogger logger)
        : base(nameof(CtrWriteTask), cancellationToken, logger)
    {
        _ctrLayer = ctrLayer;
        Attributes = attributes;
    }

    protected override Task<TrnTaskOutcome<List<CtrDeviceField>>> DoWorkAsync()
    {
        try
        {
            ICtrBaseStrategy strategy = _ctrLayer.GetStrategy();

            byte[] password = Encoding.ASCII.GetBytes(_ctrLayer.Settings.Password);

            foreach (var attribute in Attributes)
            {
                try
                {
                    CancellationToken.ThrowIfCancellationRequested();

                    TMSacWriteResult writeResult = null;
                    var strategyResult = new TMSacStrategyResult();
                    switch (attribute.WriteMode)
                    {
                        case TammDeviceFieldWriteMode.Register:
                            {
                                byte[] typedValue = (byte[])attribute.GetTypedValue(_ctrLayer);

                                writeResult = WriteRegister(attribute.ObjId, typedValue, password, strategy);

                                break;
                            }

                        case TammDeviceFieldWriteMode.ExecuteByPreparing:
                            {
                                writeResult = PerformExecuteByPreparing(attribute.ObjId, attribute.GetTypedValue(_ctrLayer), password, strategy);
                            }
                            break;

                        case TammDeviceFieldWriteMode.UploadFirmware:
                            {
                                writeResult = PerformUploadFirmware(attribute.ObjId, attribute.GetTypedValue(_ctrLayer), password, strategy, strategyResult);
                            }
                            break;

                        default:
                            throw new NotImplementedException($"{nameof(TammDeviceFieldWriteMode)}: {attribute.WriteMode}");
                    }
                    
                    if (writeResult.CommunicationResult == MeterCommunicationResult.OK_OK && writeResult.ValidaPacchettoRx == StatoPacchetto.Pacchetto_atteso)
                    {
                        Logger.WriteTrace(b => b.Add($"Successfully written [{attribute.ObjId}]", attribute.Value.ValueToString()).AddTag(TMLogTag.DeviceCommFlow));
                        attribute.AcquireValue(writeResult);
                    }
                    else
                    {
                        Logger.WriteError(b => b.Add($"Communication result: {writeResult.CommunicationResult} ValidaPacchettoRx result: {writeResult.ValidaPacchettoRx}")
                                                .AddTag(TMLogTag.DeviceCommFlow));
                        attribute.AcquireValue(new TrnTimeoutException());
                    }

                }
                catch (Exception ex)
                {
                    Logger.WriteError(ex, b => b.Add($"Fail on write:{attribute}").AddTag(TMLogTag.DeviceCommFlow));
                    attribute.AcquireValue(ex);
                }
            }

            return Task.FromResult(new TrnTaskOutcome<List<CtrDeviceField>>(Attributes));
        }
        catch (Exception ex)
        {
            Logger.WriteError(ex, b => b.AddTag(TMLogTag.DeviceCommFlow));
            return Task.FromResult(new TrnTaskOutcome<List<CtrDeviceField>>(ex));
        }
    }

    private static TMSacWriteResult WriteRegister(CtrObj objId, byte[] value, byte[] password, ICtrBaseStrategy strategy)
    {
        var writeResult = new TMSacWriteResult();
        int index = 0;

        CtrBaseWriteRegisterData reqData = strategy.Protocol.PrepareWriteRegisterData(0);
        reqData.byPASSW = password;

        DateTime dtCommandValidity = DateTime.Now;
        reqData.byDV = new byte[] { (byte)(dtCommandValidity.Year - 2000), (byte)dtCommandValidity.Month, (byte)dtCommandValidity.Day };

        ushort id = (ushort)objId;

        reqData.SetWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
        reqData.SetWObjectsElementAtIndex((byte)(id & 0xFF), index++);
        try
        {
            reqData.SetWData(value, index);
        }
        catch (Exception ex)
        {
            _ = ex;
            throw;
        }
        reqData.byNrObj++;

        (MeterCommunicationResult mcr, StatoPacchetto sp) outcome = strategy.SendWriteExecutePacket(reqData, CtrBaseStrategy.channel);
        writeResult.CommunicationResult = outcome.mcr;
        writeResult.ValidaPacchettoRx = outcome.sp;

        return writeResult;
    }

    private static TMSacWriteResult PerformExecuteByPreparing(CtrObj objId, object value, byte[] password, ICtrBaseStrategy strategy)
    {
        var writeResult = new TMSacWriteResult();
        (MeterCommunicationResult mcr, StatoPacchetto sp) outcome = new(MeterCommunicationResult.OK_OK, StatoPacchetto.Pacchetto_atteso);
        switch (objId)
        {
            case CtrObj.ClockLongFormat:
                {
                    ClockValue clockValue = (ClockValue)value;
                    strategy.SetClock(password, clockValue);
                }
                break;

            case CtrObj.SetConfigurationStatus:
                {
                    CtrConfigurationChange newState = (CtrConfigurationChange)value;
                    strategy.SendConfigurationStatus(0, password, newState);
                }
                break;

            case CtrObj.ResetDiag:
                {
                    outcome = strategy.SendResetDiag(password);
                }
                break;

            case CtrObj.ResetCodaEventi:
                {
                    outcome = strategy.SendResetEvents(password);
                }
                break;

            case CtrObj.ForceCall:
                {
                    outcome = strategy.SendFcall(password, 1, CtrFcallMode.Inbound);
                }
                break;

            case CtrObj.Custom111AObject:
            case CtrObj.SostituzioneBatterie:
                {
                    InfoSosBat[] infoSosBat = (InfoSosBat[])value;
                    outcome = strategy.SendFsosbat(password, infoSosBat);
                }
                break;
            case CtrObj.DisattivaSigilli:
                {
                    Sigilli sigilli = (Sigilli)value;
                    outcome = strategy.SendFdsig(password, sigilli);
                }
                break;
            case CtrObj.AttivaSigilli:
                {
                    Sigilli sigilli = (Sigilli)value;
                    outcome = strategy.SendFasig(password, sigilli);
                }
                break;

            case CtrObj.Custom9133Object:
                {
                    Byte[] minutesSostSens = Encoding.ASCII.GetBytes((string)value);
                    var customStrategy = (ICtrPFHMStrategy)strategy;
                    customStrategy.SendFsostSens(password, minutesSostSens[0]);
                }
                break;

            default:
                throw new NotImplementedException();
        }

        writeResult.CommunicationResult = outcome.mcr;
        writeResult.ValidaPacchettoRx = outcome.sp;

        return writeResult;
    }

    private static TMSacWriteResult PerformUploadFirmware(CtrObj objId, object value, byte[] password, ICtrBaseStrategy strategy, IStrategyResult strategyResult)
    {
        var writeResult = new TMSacWriteResult();

        switch (objId)
        {
            case CtrObj.Pdr:
                {
                    // TMBL [CR] unsàdaffà
                    //strategy.SendFirmware(0, password, strategyResult);
                    writeResult.CommunicationResult = strategy.ExecuteResult;
                }
                break;

            default:
                throw new NotImplementedException();
        }

        return writeResult;
    }

    public List<CtrDeviceField> Attributes { get; protected set; }

    protected override List<CtrDeviceField> DefaultResult => Attributes;
}