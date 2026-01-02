using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms.Layers;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Comm.Dlms
{
    public class HDLCWriteTask : TrnTask<List<HDLCRawField>>
    {
        private readonly IHDLCLayer _hdlcLayer;
        private readonly HDLCSettings _settings;
        private readonly List<HDLCRawField> _attributes;
        private TaskCompletionSource<Tsm.Buffer> _sendResult;

        public HDLCWriteTask(IHDLCLayer hdlcLayer, HDLCSettings settings, List<HDLCRawField> attributes, CancellationToken cancellationToken, ITrnLogger logger)
            : base(nameof(HDLCWriteTask), cancellationToken, logger)
        {
            _hdlcLayer = hdlcLayer;
            _hdlcLayer.DataReceived += _hdlcChannel_DataReceived;
            _settings = settings;
            _attributes = attributes;
        }

        private void _hdlcChannel_DataReceived(object sender, Tsm.DataEventArgs e)
        {
            if (_sendResult is not null)
                _sendResult.TrySetResult(e.Buffer);
        }

        protected async override Task<TrnTaskOutcome<List<HDLCRawField>>> DoWorkAsync()
        {
            try
            {
                Exception encounteredException = null;

                foreach (var attribute in _attributes)
                {
                    CancellationToken.ThrowIfCancellationRequested();

                    if (encounteredException is null)
                    {
                        try
                        {
                            Tsm.Buffer bufResponse = await SendAsync(attribute.Value).ConfigureAwait(false);
                            attribute.AcquireValue(bufResponse);
                        }
                        catch (Exception ex)
                        {
                            attribute.AcquireValue(ex);
                            Logger.WriteError(ex, b => b.Add($"Unexpected error when writing:{attribute} - value:{attribute.Value.ValueToString()}")
                                                    .AddTag(TMLogTag.DeviceCommFlow));
                        }
                    }
                    else
                    {
                        attribute.AcquireValue(encounteredException);
                    }
                }

                return new TrnTaskOutcome<List<HDLCRawField>>(_attributes);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, b => b.AddTag(TMLogTag.DeviceCommFlow));
                return new TrnTaskOutcome<List<HDLCRawField>>(ex);
            }
        }

        private Task<Tsm.Buffer> SendAsync(byte[] packet)
        {
            //Tsm.Buffer bufResponse = null;

            _sendResult = new TaskCompletionSource<Tsm.Buffer>();

            //Tsm.Buffer buffer = new Tsm.Buffer((uint)(packet.Length + 32));

            //for (int i = 0; i < packet.Length; ++i)
            //    buffer[buffer.Start + i] = packet[i];

            //buffer.End = buffer.Start + packet.Length;

            //await buffer.WriteAsync(packet, 0, packet.Length).ConfigureAwait(false);

            //var result = await _hdlcChannel.SendAsync(buffer).ConfigureAwait(false);
            ////if (result. is not null)
            ////    throw new Tsm.TsmException(result);

            //if (!mreDataReceived.WaitOne((int)((_settings.Retries + 2) * _settings.Timeout)))
            //    throw new TSM.TSMStabilizedException();


            //await _sendResult.Task..ConfigureAwait(false);

            return _sendResult.Task;
        }

        protected override List<HDLCRawField> DefaultResult => _attributes;
    }
}