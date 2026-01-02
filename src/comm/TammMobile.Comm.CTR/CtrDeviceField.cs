using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Diagnostics;
using System.Globalization;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr;

public abstract class CtrDeviceField : TMDeviceField
{
    public CtrDeviceField(CtrObj objId,
                            ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
        : base(device, microOpeParam, modelParams)
    {
        ObjId = objId;

        ValueException = new TammMissingDeviceValueException();

        Name = string.Format(CultureInfo.InvariantCulture, "{0}, {1}={2}", GetType().Name.Replace("Attribute", string.Empty), ObjId, ((ushort)ObjId));

        WriteMode = TammDeviceFieldWriteMode.Register;
    }

    public CtrObj ObjId { get; private set; }

    public virtual object GetTypedValue(ICtrLayer layer)
    {
        return null;
    }
}

public abstract class CtrDeviceField<T> : CtrDeviceField
{
    public CtrDeviceField(CtrObj objId, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
        : base(objId, device, microOpeParam, modelParams)
    {        
    }

    protected object _acquiredValue;

    public sealed override ITammDeviceField AcquireValue(object value)
    {
        try
        {
            _acquiredValue = value;

            if (value is Exception exception)
            {
                Trace.WriteLine(string.Format("{0:yyyyMMdd hh:mm:ss} Acquire failed for {1}: {2}", DateTime.Now, this, exception.Message));
                throw exception;
            }
            else if (value is TMSacWriteResult writeResult)
            {
                if (writeResult.CommunicationResult != MeterCommunicationResult.OK_OK)
                {
                    throw new TammCriticalDeviceValueException($"Communication result: {writeResult.CommunicationResult}");
                }

                ValueException = null;
            }
            else if (value is TMSacStrategyResult strategyResult)
            {
                ValueException = null;
                OnAcquireValue(strategyResult);
            }
            else
                throw new ArgumentException($"{nameof(value)}: {value?.GetType()?.Name}");
        }
        catch (TammCriticalDeviceValueException ex)
        {
            Device.Logger.WriteError(ex, b => b.Add($"Fail on Acquire:{ToString()}"));
            ValueException = ex;
            //intentional not rethrown
        }
        catch (Exception ex)
        {
            Device.Logger.WriteError(ex, b => b.Add($"Fail on Acquire:{ToString()}"));
            ValueException = new TammCriticalDeviceValueException(ex);
            //intentional not rethrown
        }

        return this;
    }

    protected abstract void OnAcquireValue(TMSacStrategyResult value);

    public virtual void SetValue(T value)
    {
        SetValue(value, null, true);
    }

    public virtual void SetValue(T value, TammDeviceValueException valueException)
    {
        SetValue(value, valueException, IsExpected);
    }

    public virtual void SetValue(T value, TammDeviceValueException valueException, bool isExpected)
    {
        ValueException = valueException;
        Value = value;
        IsExpected = isExpected;
    }

    public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
    {
        //managed by derived classes
    }

    protected override sealed object OnGetValue()
    {
        return Value;
    }

    public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
    {
        //managed by derived classes
    }

    protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
    {
        //managed by derived classes
    }

    protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
    {
        //managed by derived classes
    }

    protected override string BuildDescriptiveValue(IDeviceValues values)
    {
        //managed by derived classes
        return null;
    }

    public new abstract T Value { get; protected set; }

    public override Type ValueType { get { return typeof(T); } }
}