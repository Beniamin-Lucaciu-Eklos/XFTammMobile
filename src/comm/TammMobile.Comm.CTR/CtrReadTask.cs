using PersistentStore;
using SACObjects.Communications.Protocols;
using SACObjects.Communications.Strategies;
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

public class CtrReadTask : TrnTask<List<CtrDeviceField>>
{
    protected readonly ICtrLayer _ctrLayer;

    public CtrReadTask(ICtrLayer ctrLayer, List<CtrDeviceField> attributes, CancellationToken cancellationToken, ITrnLogger logger)
        : base(nameof(CtrReadTask), cancellationToken, logger)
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
                CancellationToken.ThrowIfCancellationRequested();

                Logger.WriteTrace(b => b.Add($"Reading: {attribute}").AddTag(TMLogTag.DeviceCommFlow));

                string rawValue = null;
                try
                {
                    CancellationToken.ThrowIfCancellationRequested();

                    var strategyResult = new TMSacStrategyResult();
                    bool bResultFilled = false;
                    const bool tmCheck = false;

                    switch (attribute.ReadMode)
                    {
                        case TammDeviceFieldReadMode.Value:
                            {
                                strategy.AskForRegister(new CtrObj[] { attribute.ObjId }, CtrBaseStrategy.channel, password, strategyResult, ref bResultFilled, tmCheck);
                                break;
                            }
                        case TammDeviceFieldReadMode.TraceC:
                            {
                                bool useTraceC = true;
                                byte byPeriod = (byte)TraceCPeriod.period1h;
                                strategy.AskForTrace(useTraceC, new CtrObj[] { attribute.ObjId }, CtrBaseStrategy.channel, password, byPeriod, strategyResult, ref bResultFilled);
                                break;
                            }
                        case TammDeviceFieldReadMode.Table:
                            {
                                strategy.AskForEvents(CtrBaseStrategy.channel, password, strategyResult, ref bResultFilled);
                                break;
                            }

                        default:
                            throw new NotSupportedException($"Unsupported {attribute.Name}");
                    }

                    if (bResultFilled)
                    {
                        Logger.WriteTrace(b => b.Add($"Successfully read [{attribute.ObjId}]", attribute).Add(rawValue.ValueToString()).AddTag(TMLogTag.DeviceCommFlow));
                        attribute.AcquireValue(strategyResult);
                        Logger.WriteTrace(b => b.Add($"Successfully acquired [{attribute.ObjId}]", attribute.Value.ValueToString()).AddTag(TMLogTag.DeviceCommFlow));
                    }
                    else
                    {
                        attribute.AcquireValue(new TammCriticalDeviceValueException($"Unable to read {attribute.Name}"));
                    }
                }
                catch (OperationCanceledException ex)
                {
                    attribute.AcquireValue(ex);
                }
                catch (TammDeviceValueException ex)
                {
                    Logger.WriteError(ex, b => b.Add($"Fail on read:{attribute} {rawValue}").AddTag(TMLogTag.DeviceCommFlow));
                    attribute.AcquireValue(ex);
                }
                catch (Exception ex)
                {
                    Logger.WriteError(ex, b => b.Add($"Fail on read:{attribute} {rawValue}").AddTag(TMLogTag.DeviceCommFlow));
                    attribute.AcquireValue(new TammCriticalDeviceValueException(ex.Message, null, rawValue, ex));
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

    public List<CtrDeviceField> Attributes { get; protected set; }

    protected override List<CtrDeviceField> DefaultResult => Attributes;
}