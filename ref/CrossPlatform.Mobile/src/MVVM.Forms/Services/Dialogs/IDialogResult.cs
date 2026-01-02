using System;

namespace Terranova.CrossPlatform.Mobile.MVVM.Services.Dialogs;

public interface IDialogResult
{
    Exception Exception { get; }
    IDialogParameters Parameters { get; }
}
