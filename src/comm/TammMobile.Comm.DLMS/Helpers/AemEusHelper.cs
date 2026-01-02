using System.Threading;
using System.Threading.Tasks;
using Tsm.Comm;

namespace TammMobile.Comm.Dlms.Helpers
{
    public static class AemEusHelper
    {
        public static async Task WakeUpOpticalPortForAemEusDevice(IUartConnection uc)
        {
            using CancellationTokenSource cts = new CancellationTokenSource();

            byte[] input = new byte[1200];

            for (int i = 0; i < input.Length; i++)
                input[i] = 0x55;
            Tsm.Buffer buf = new Tsm.Buffer((uint)input.Length);
            buf.Write(input, 0, input.Length);
            buf.Flip();

            await uc.SendAsync(buf, cts.Token).ConfigureAwait(false);
            await Task.Delay(1000).ConfigureAwait(false);
        }
    }
}
