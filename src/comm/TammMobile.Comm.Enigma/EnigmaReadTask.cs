using TammMobile.Comm.Enigma.Layers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Tsm;

namespace TammMobile.Comm.Enigma
{
    public class EnigmaReadTask : TrnTask<EnigmaFieldBase[]>
    {
        private EnigmaConnection _channel;
        private EnigmaFieldBase[] _attributes;

        public EnigmaReadTask(EnigmaConnection channel, EnigmaFieldBase[] attributes)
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
                        _channel.Read(attribute);
                        attribute.AcquireValue(null);

                        TrnLogger.Instance.WriteInfo("Read:{0} - value:{1}", attribute.ToString(),
                                            attribute.Value.ValueToString(attribute.ValueType == typeof(string)));
                    }
                    catch (CriticalValueException ex)
                    {
                        TrnLogger.Instance.WriteError("Fail on reading:{0}", attribute.ToString());
                        attribute.Invalidate(ex);
                    }
                    catch (TsmFixupException ex)
                    {
                        TrnLogger.Instance.WriteError("Fail on reading:{0}", attribute.ToString());
                        attribute.Invalidate(new CriticalValueException("OperationTimeout".GetClientResource(), ex));
                    }
                    catch (Exception ex)
                    {
                        TrnLogger.Instance.WriteError("Fail on reading:{0}", attribute.ToString());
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