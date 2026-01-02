using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.ViewModels
{
    public static class TrnProgressViewModelExtensions
    {
        public static void BeginInvokeOnMainThread(this TrnProgressViewModel viewModel, Action action, int delayMsecs = 0)
        {
            Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(async () =>
            {
                await Task.Delay(delayMsecs);
                action();
            });
        }
    }
}
