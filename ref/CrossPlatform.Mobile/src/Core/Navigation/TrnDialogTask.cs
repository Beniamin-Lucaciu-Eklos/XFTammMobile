//using Prism.Services.Dialogs;
//using System;
//using System.Threading.Tasks;

//namespace Terranova.CrossPlatform.Mobile.Core.Navigation
//{
//    public class TrnDialogTask<TResult> : Task<ITrnDialogOutcome<TResult>>
//    {
//        public TrnDialogTask(IDialogService dialog, string name, ITrnNavigationParameters parameters)
//            : base(DoWork(dialog, name, parameters))
//        {
//        }

//        private static Func<ITrnDialogOutcome<TResult>> DoWork(IDialogService dialog, string name, ITrnNavigationParameters parameters)
//        {
//            return Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(() =>
//            {
//                var tcs = new TaskCompletionSource<ITrnDialogOutcome>();

//                try
//                {
//                    dialog.ShowDialog(name, parameters, result =>
//                    {
//                        tcs.SetResult(new TrnDialogOutcome(result));
//                    });
//                }
//                catch (Exception ex)
//                {
//                    tcs.SetResult(new TrnDialogOutcome(ex));
//                }

//                return tcs.Task;
//            });

//            //return new Func<ITrnDialogOutcome<TResult>>(() => new TrnDialogOutcome<TResult>(function()));
//        }
//    }
//}
