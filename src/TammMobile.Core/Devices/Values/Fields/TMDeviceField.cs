using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Core.Devices
{
    public interface ITMDeviceField : ITammDeviceField
    {
        string DescriptiveValue { get; }
        string PreviousDescriptiveValue { get; }

        void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting);

        Exception AcknowledgeReading(IDeviceValues valuesForReading, Exception operationException);

        Exception AcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting, Exception operationException);

        void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading);

        ITMDevice Device { get; }

        MicroOperationParam MicroOpeParam { get; }
    }

    public abstract class TMDeviceField : TammDeviceField, ITMDeviceField
    {
        protected TMDeviceField(ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] parameters)
            : base(parameters)
        {
            Device = device;
            MicroOpeParam = microOpeParam;
        }

        public string DescriptiveValue { get; set; }

        public string PreviousDescriptiveValue { get; set; }

        public bool IsSkipWriting { get; protected set; }

        public abstract void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting);

        public abstract void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading);

        protected abstract void OnAcknowledgeReading(IDeviceValues valuesForReading);

        public Exception AcknowledgeReading(IDeviceValues valuesForReading, Exception operationException)
        {
            Exception exAcknowlegde = null;

            try
            {
                if (operationException is not null)
                    throw operationException;

                if (IsValid)
                {
                    try
                    {
                        PreviousDescriptiveValue = BuildDescriptiveValue(valuesForReading);
                    }
                    catch (Exception)
                    {
                        //intentionally not rethrown
                    }

                    OnAcknowledgeReading(valuesForReading);

                    try
                    {
                        DescriptiveValue = BuildDescriptiveValue(valuesForReading);
                    }
                    catch (Exception)
                    {
                        //intentionally not rethrown
                    }
                }
                else
                {
                    exAcknowlegde = ValueException;
                    InvalidateReading(ValueException, valuesForReading);
                }
            }
            catch (TammDeviceValueException ex)
            {
                exAcknowlegde = ex;
                try
                {
                    InvalidateReading(ex, valuesForReading);
                }
                catch
                {
                    // intentionally not rethrown
                }
                // intentionally not rethrown
            }
            catch (Exception ex)
            {
                exAcknowlegde = ex;
                try
                {
                    InvalidateReading(new TammCriticalDeviceValueException(ex), valuesForReading);
                }
                catch
                {
                    // intentionally not rethrown
                }
                // intentionally not rethrown
            }

            return exAcknowlegde;
        }

        protected abstract void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting);

        public Exception AcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting, Exception operationException)
        {
            Exception exAcknowlegde = null;
            try
            {
                if (operationException is not null)
                    throw operationException;

                PreviousDescriptiveValue = BuildDescriptiveValue(valuesForReading);
                OnAcknowledgeWriting(valuesForReading, valuesForWriting);
                DescriptiveValue = BuildDescriptiveValue(valuesForWriting);
            }
            catch (Exception ex)
            {
                exAcknowlegde = ex;

                try
                {
                    InvalidateReading(new TammCriticalDeviceValueException(ex), valuesForReading);
                }
                catch
                {
                    // intentionally not rethrown
                }
                // intentionally not rethrown
            }

            return exAcknowlegde;
        }

        protected abstract string BuildDescriptiveValue(IDeviceValues values);

        public ITMDevice Device { get; private set; }

        public MicroOperationParam MicroOpeParam { get; private set; }
    }
}