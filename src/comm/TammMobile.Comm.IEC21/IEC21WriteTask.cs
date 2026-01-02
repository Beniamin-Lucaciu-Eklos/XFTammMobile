using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21.Attributes;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Comm.IEC21
{
    public class IEC21WriteTask : TrnTask<List<IEC21TMDeviceField>>
    {
        private IIEC21Layer _iec21Layer;
        private List<IEC21TMDeviceField> _attributes;

        public IEC21WriteTask(IIEC21Layer iec21Layer, List<IEC21TMDeviceField> attributes, CancellationToken cancellationToken, ITrnLogger logger)
            : base(nameof(IEC21WriteTask), cancellationToken, logger)
        {
            _iec21Layer = iec21Layer;
            _attributes = attributes;
        }

        protected override async Task<TrnTaskOutcome<List<IEC21TMDeviceField>>> DoWorkAsync()
        {
            try
            {
                foreach (var attribute in _attributes)
                {
                    try
                    {
                        CancellationToken.ThrowIfCancellationRequested();

                        IEC21TypedValue value = attribute.TypedValue;

                        for (int i = 0; i < value.Keys.Count; i++)
                        {
                            string command = $"{value.Keys.ElementAt(i)}({value.Values.ElementAt(i)})";
                            await _iec21Layer.WriteAsync(command, attribute.CommandTypeId, CancellationToken).ConfigureAwait(false);

                            Logger.WriteTrace(b => b.Add("Successfully written", attribute)
                            .Add("Command", command)
                            .AddTag(TMLogTag.DeviceCommFlow));
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.WriteError(ex, b => b.Add($"Fail on write:{attribute}").AddTag(TMLogTag.DeviceCommFlow));
                        attribute.AcquireValue(ex);
                    }
                }

                return new TrnTaskOutcome<List<IEC21TMDeviceField>>(_attributes);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, b => b.AddTag(TMLogTag.DeviceCommFlow));
                return new TrnTaskOutcome<List<IEC21TMDeviceField>>(ex);
            }
        }

        public List<IEC21TMDeviceField> Attributes { get; protected set; }

        protected override List<IEC21TMDeviceField> DefaultResult => Attributes;
    }
}