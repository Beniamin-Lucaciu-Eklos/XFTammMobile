using System;

namespace Terranova.CrossPlatform.Mobile.MVVM.Services.Dialogs;

public interface IDialogAware
{
    bool CanCloseDialog();

    void OnDialogClosed();

    void OnDialogOpened(IDialogParameters parameters);

    event Action<IDialogParameters> RequestClose;
}
