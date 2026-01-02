using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm;
using static System.FormattableString;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes
{
    public abstract class FiorentiniNfcDeviceField : TMDeviceField
    {
        public byte Command { get; protected set; }

        protected FiorentiniNfcDeviceField(byte command, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] parameters)
            : base(device, microOpeParam, parameters)
        {
            Command = command;
            Name = Invariant($"{GetType().Name.Replace("Attribute", string.Empty)} - Command: {Command.ToHexString()}");
        }

        public sealed override ITammDeviceField AcquireValue(object value)
        {
            try
            {
                if (value is TsmFixupException tsmFixupException)
                {
                    throw new TrnTimeoutException(tsmFixupException);
                }
                else if (value is TsmException tsmException)
                {
                    throw tsmException;
                }
                else if (value is Exception exception)
                {
                    throw exception;
                }
                else
                {
                    ValueException = null;

                    try
                    {
                        OnAcquireValue(value);
                    }
                    catch (Exception ex)
                    {
                        _ = ex;
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                Device.Logger.WriteError(ex, b => b.Add($"Fail on Acquire:{ToString()}"));
                ValueException = new TammCriticalDeviceValueException(ex);
                //intentional no rethrow
            }

            return this;
        }

        protected abstract void OnAcquireValue(object value);
    }
}
