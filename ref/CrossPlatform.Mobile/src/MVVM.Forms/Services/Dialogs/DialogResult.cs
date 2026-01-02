using System;

namespace Terranova.CrossPlatform.Mobile.MVVM.Services.Dialogs;

internal class DialogResult : IDialogResult
{
    public Exception Exception { get; set; }
    public IDialogParameters Parameters { get; set; }
}
