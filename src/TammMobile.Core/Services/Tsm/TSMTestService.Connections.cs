#if DEBUG_TEST_FEATURES
using System;
using System.Threading.Tasks;
using Tsm.Comm;

namespace TammMobile.Core.Services.Tsm
{
    public partial class TSMTestService : ITSMTestService
    {
        public Task<ICommDevice> GetCommDevice()
        {
            try
            {
                ICommDevice device = null;

                //using (CommDevicesObservableCollection coc = global::Tsm.Tsm.StartEnumeratingDevices())
                //{
                //    object mtx = new object();
                //    TaskCompletionSource<bool> tcs = null;

                //    coc.CollectionChanged += (src, e) =>
                //    {
                //        lock (mtx)
                //        {
                //            if (e.NewItems is not null && e.NewItems.Count != 0)
                //            {
                //                tcs?.TrySetResult(true);
                //            }
                //        }
                //    };

                //    while (true)
                //    {
                //        lock (mtx)
                //        {
                //            try
                //            {
                //                device = coc.FirstOrDefault(
                //                    c =>
                //                        c is not null && (
                //                            c.Name.Contains("PerInterface") ||
                //                            c.Name.Contains("KMK") ||
                //                            c.Name.Contains("TW TeamWare") ||
                //                            c.Name.Contains("TesPro") ||
                //                            c.Name.Contains("BIRD")
                //                        )
                //                );
                //                if (device is not null)
                //                    break;
                //            }
                //            catch (InvalidOperationException)
                //            {
                //                /* continue */
                //            }

                //            tcs = new TaskCompletionSource<bool>();
                //        }

                //        await tcs.Task.ConfigureAwait(false);
                //    }
                //}

                return Task.FromResult(device);
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

    }
}
#endif