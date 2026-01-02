using Terranova.CrossPlatform.Mobile.MVVM.Commands;
using Terranova.CrossPlatform.Mobile.MVVM.Mvvm;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries;
using Xamarin.Forms;
using Terranova.CrossPlatform.Mobile.MVVM.Services.Dialogs;
using System;

namespace Terranova.CrossPlatform.Mobile.Core.ViewModels
{
    public enum TrnMessagBoxKind
    {
        OK,
        OKCancel,
        YesNo,
        YesNoCancel
    }

    public enum TrnMessageBoxResult
    {
        OK,
        Yes,
        No,
        Cancel,
        None
    }

    public class TrnMessageBoxViewModel : BindableBase, IDialogAware
    {
        public TrnMessageBoxViewModel()
        {
            CloseCommand = new DelegateCommand<string>(x => OnCloseCommandExecuted(x));
        }

        private void OnCloseCommandExecuted(string parameter)
        {
            switch (TrnMessagBoxKind)
            {
                case TrnMessagBoxKind.OK:
                    RequestClose.Invoke(new TrnDialogOutcome<TrnMessageBoxResult>(TrnMessageBoxResult.OK));
                    break;

                case TrnMessagBoxKind.OKCancel:
                    RequestClose.Invoke(new TrnDialogOutcome<TrnMessageBoxResult>(parameter == "Button1"
                                                                            ? TrnMessageBoxResult.Cancel
                                                                            : TrnMessageBoxResult.OK));
                    break;

                case TrnMessagBoxKind.YesNo:
                    RequestClose.Invoke(new TrnDialogOutcome<TrnMessageBoxResult>(parameter == "Button1"
                                                                            ? TrnMessageBoxResult.No
                                                                            : TrnMessageBoxResult.Yes));
                    break;

                case TrnMessagBoxKind.YesNoCancel:
                    RequestClose.Invoke(new TrnDialogOutcome<TrnMessageBoxResult>(parameter == "Button1"
                                                                            ? TrnMessageBoxResult.Cancel
                                                                            : (parameter == "Button2"
                                                                                ? TrnMessageBoxResult.No
                                                                                : TrnMessageBoxResult.Yes)));
                    break;
            }
        }

        public string Title { get; set; }

        public string Message { get; set; }

        public string Button1Text { get; set; }
        public string Button2Text { get; set; }
        public string Button3Text { get; set; }

        public string ImageSource { get; set; }

        public event Action<IDialogParameters> RequestClose;

        public DelegateCommand<string> CloseCommand { get; }

        public bool CanCloseDialog() => true;

        public TrnMessagBoxKind TrnMessagBoxKind { get; set; }

        public void OnDialogOpened(IDialogParameters parameters)
        {
            if (parameters.ContainsKey(nameof(TrnMessagBoxKind)))
                TrnMessagBoxKind = parameters.GetValue<TrnMessagBoxKind>(nameof(TrnMessagBoxKind));

            switch (TrnMessagBoxKind)
            {
                case TrnMessagBoxKind.OK:
                    Button1Text = (string)Application.Current.Resources[Strings.OKStringKey];
                    break;

                case TrnMessagBoxKind.OKCancel:
                    Button1Text = (string)Application.Current.Resources[Strings.CancelStringKey];
                    Button2Text = (string)Application.Current.Resources[Strings.OKStringKey];
                    break;

                case TrnMessagBoxKind.YesNo:
                    Button1Text = (string)Application.Current.Resources[Strings.NoStringKey];
                    Button2Text = (string)Application.Current.Resources[Strings.YesStringKey];
                    break;

                case TrnMessagBoxKind.YesNoCancel:
                    Button1Text = (string)Application.Current.Resources[Strings.YesStringKey];
                    Button2Text = (string)Application.Current.Resources[Strings.NoStringKey];
                    Button3Text = (string)Application.Current.Resources[Strings.CancelStringKey];
                    break;
            }

            if (parameters.ContainsKey(nameof(Button1Text)))
                Button1Text = parameters.GetValue<string>(nameof(Button1Text));

            if (parameters.ContainsKey(nameof(Button2Text)))
                Button2Text = parameters.GetValue<string>(nameof(Button2Text));

            if (parameters.ContainsKey(nameof(Button3Text)))
                Button3Text = parameters.GetValue<string>(nameof(Button3Text));

            if (parameters.ContainsKey(nameof(Title)))
                Title = parameters.GetValue<string>(nameof(Title));

            if (parameters.ContainsKey(nameof(Message)))
                Message = parameters.GetValue<string>(nameof(Message));

            if (parameters.ContainsKey(nameof(ImageSource)))
                ImageSource = parameters.GetValue<string>(nameof(ImageSource));

            RaisePropertyChanged(nameof(Message));
            RaisePropertyChanged(nameof(Title));
            RaisePropertyChanged(nameof(ImageSource));
            RaisePropertyChanged(nameof(TrnMessagBoxKind));
        }

        public void OnDialogClosed()
        {
            //nothing to do here
        }
    }
}