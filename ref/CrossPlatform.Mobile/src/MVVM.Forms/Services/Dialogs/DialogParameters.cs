using Terranova.CrossPlatform.Mobile.MVVM.Common;

namespace Terranova.CrossPlatform.Mobile.MVVM.Services.Dialogs;

public class DialogParameters : ParametersBase, IDialogParameters
{
    public DialogParameters()
    {
    }

    public DialogParameters(string query)
        : base(query)
    {
    }
}
