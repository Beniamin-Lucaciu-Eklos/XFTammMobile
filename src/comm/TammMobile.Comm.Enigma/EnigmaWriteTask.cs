using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Comm.Enigma.Layers;
using Tsm;
using TammMobile.Core.Devices;
using TammMobile.Core;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using System.Threading.Tasks;
using TammMobile.Resources;

namespace TammMobile.Comm.Enigma
{
    public class EnigmaWriteTask : TrnTask<EnigmaFieldBase[]>
    {
        private EnigmaConnection _channel;
        private EnigmaFieldBase[] _attributes;

        public EnigmaWriteTask(EnigmaConnection channel, params EnigmaFieldBase[] attributes)
            : base("")
        {
            _channel = channel;
            _attributes = attributes;
        }

        protected override async Task<TrnTaskOutcome<EnigmaFieldBase[]>> DoWork()
        {
            try
            {
                foreach (var attribute in _attributes)
                {
                    try
                    {
                        if (attribute.WriteMode == TMDeviceFieldWriteMode.Program)
                            _channel.Write(attribute);
                        else if (attribute.WriteMode == TMDeviceFieldWriteMode.Exec)
                            _channel.Exec(attribute);
                        else if (attribute.WriteMode == TMDeviceFieldWriteMode.UploadFirmware)
                            _channel.UploadFirmware(attribute);
                        else
                            throw new InvalidOperationException(string.Format("Unknown Write mode: {0}", attribute.WriteMode));

                        attribute.AcquireValue(null);

                        TrnLogger.Instance.WriteInfo("Successfully written:{0} - value:{1}", attribute.ToString(),
                                            attribute.Value.ValueToString(attribute.ValueType == typeof(string)));
                    }
                    catch (CriticalValueException ex)
                    {
                        TrnLogger.Instance.WriteError("Fail on writing:{0} - value:{1} - error:{2}", attribute.ToString(),
                                            attribute.Value.ValueToString(attribute.ValueType == typeof(string)), ex.Message);
                        attribute.Invalidate(ex);
                    }
                    catch (TsmFixupException ex)
                    {
                        TrnLogger.Instance.WriteError("Fail on writing:{0} - value:{1} - error:{2}", attribute.ToString(),
                                            attribute.Value.ValueToString(attribute.ValueType == typeof(string)), ex.Message);
                        attribute.Invalidate(new CriticalValueException("OperationTimeout".GetClientResource(), ex));
                    }
                    catch (Exception ex)
                    {
                        TrnLogger.Instance.WriteError("Fail on writing:{0} - value:{1} - error:{2}", attribute.ToString(),
                                            attribute.Value.ValueToString(attribute.ValueType == typeof(string)), ex.Message);
                        attribute.Invalidate(new CriticalValueException(ex));
                    }
                }

                return new TrnTaskOutcome<EnigmaFieldBase[]>(_attributes);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                return new TrnTaskOutcome<EnigmaFieldBase[]>(ex);
            }
        }

        protected override EnigmaFieldBase[] DefaultResult { get { return _attributes; } }
    }
}
