using System;
using System.Windows.Input;
using Terranova.CrossPlatform.Mobile.MVVM.Ioc;
using Terranova.CrossPlatform.Mobile.MVVM.Xaml;
using Xamarin.Forms;
using Xamarin.Forms.Internals;

namespace Terranova.CrossPlatform.Mobile.MVVM.Services.Dialogs.Xaml;

[ContentProperty(nameof(Name))]
public class ShowDialogExtension : Terranova.CrossPlatform.Mobile.MVVM.Xaml.ParentPageAwareExtension<ICommand>, ICommand
{
    public static Lazy<IDialogService> LazyDialogService = new Lazy<IDialogService>(() =>
    {
        return ContainerLocator.Container.Resolve<IDialogService>();
    });

    public string Name { get; set; }

    public bool IsExecuting { get; set; }

    public event EventHandler CanExecuteChanged;

    public bool CanExecute(object parameter) =>
        !IsExecuting;

    public void Execute(object parameter)
    {
        IsExecuting = true;
        CanExecuteChanged(this, EventArgs.Empty);

        try
        {
            var parameters = parameter.ToDialogParameters(TargetElement);
            var dialogService = LazyDialogService.Value;
            dialogService.ShowDialog(Name, parameters, DialogClosedCallback);
        }
        catch (Exception ex)
        {
            Log.Warning("Error", $"An unexpected error occurred while showing the Dialog '{Name}'.\n{ex}");
        }
    }

    private void DialogClosedCallback(IDialogResult result)
    {
        OnDialogClosed(result);

        IsExecuting = false;
        CanExecuteChanged(this, EventArgs.Empty);
    }

    protected virtual void OnDialogClosed(IDialogResult result)
    {
        if (result.Exception is not null)
        {
            Log.Warning("Warning", $"Dialog '{Name}' closed with an error:\n{result.Exception}");
        }
    }

    protected override ICommand ProvideValue() =>
        this;
}
