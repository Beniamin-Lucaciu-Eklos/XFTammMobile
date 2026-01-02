#if DEBUG_TEST_FEATURES
using System;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Physical;
using Tsm;
using Tsm.Comm;

namespace TammMobile.Comm.Shared.Layers
{
    public class TMLowerLayerFake : UartConnection<TMCommDeviceFake>
    {
        public TMLowerLayerFake(TMCommDeviceFake device, TimeSpan closeTimeout)
            : base(device, closeTimeout)
        {
        }

        public override Task CloseAsync(TimeSpan closeTimeout, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        public override Task<Result> SendAsync(Tsm.Buffer buf, CancellationToken cancellationToken)
        {
            Device.Logger.WriteTrace("Data sent: {0}", buf.ToHexString());

            if (SimulateFail)
            {
                SimulateFail = false;
                return Task.FromResult(Result.OtherError);
            };

            buf.Position = buf.Length;
            if (BytesReceived is not null)
            {
                Task.Run(async () =>
                {
                    using (Tsm.Buffer buf1 = new Tsm.Buffer((uint)BytesReceived.Length))
                    {
                        try
                        {
                            if (DelaysDataReceived != TimeSpan.Zero)
                            {
                                buf1.Write(BytesReceived, 0, 1);
                                buf1.Flip();

                                OnDataReceived(this, new DataEventArgs(buf1));

                                await Task.Delay(DelaysDataReceived).ConfigureAwait(false);

                                if (DelaysDataReceived.TotalSeconds < 1)
                                {
                                    buf1.Flip();
                                }

                                buf1.Write(BytesReceived, 1, 1);
                                buf1.Flip();

                                OnDataReceived(this, new DataEventArgs(buf1));
                            }
                            else
                            {
                                buf1.Write(BytesReceived, 0, BytesReceived.Length);
                                buf1.Flip();

                                OnDataReceived(this, new DataEventArgs(buf1));
                            }
                        }
                        finally
                        {
                            DelaysDataReceived = TimeSpan.Zero;
                            BytesReceived = null;
                        }
                    }
                });
            }

            return Task.FromResult(Result.Success);
        }

        public override Task ChangeUARTModeAsync(uint baudRate, byte dataBits, Parity parity, StopBits stopBits, bool isHardFlowControlMode, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        public override Task SendBreakAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        public override Task OpenAsync(TimeSpan openTimeout, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        protected override Task SetModeAsync(uint baudRate, byte dataBits, Parity parity, StopBits stopBits, bool isHardFlowControlMode, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        public static byte[] BytesReceived { get; set; }

        public static bool SimulateFail { get; set; } = false;

        public static TimeSpan DelaysDataReceived { get; set; } = TimeSpan.Zero;
    }
}
#endif