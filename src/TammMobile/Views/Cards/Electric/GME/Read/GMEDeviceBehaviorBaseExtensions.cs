using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Electric.GME.Read
{
    public static class GMEDeviceBehaviorExtensions
    {
        public static void SetBindingsFor(this TrnEntry trnEntry, string deviceBehaviorViewModel)
        {
            trnEntry.SetBinding(TrnEntry.BindingContextProperty, deviceBehaviorViewModel);
            trnEntry.SetBinding(TrnEntry.TextProperty, "Description");
            trnEntry.SetBinding(TrnEntry.EntryBackgroundColorProperty, "Background");
            trnEntry.SetBinding(TrnEntry.EntryTextColorProperty, "Foreground");
            trnEntry.SetBinding(TrnEntry.IsVisibleProperty, "IsVisible");
        }

        public static void AppendWithCurrentDiagnosticWithFrameEditor(this StackLayout stackLayout,
            string bindingPath,
            string contentResourceKey)
        {
            Frame frameCurrentDiagnostic = new Frame
            {
                Padding = new Thickness(6),
                CornerRadius = 4,
                HasShadow = false
            };
            frameCurrentDiagnostic.SetBinding(Frame.BindingContextProperty, bindingPath);
            frameCurrentDiagnostic.SetBinding(Frame.BackgroundColorProperty, "Background");
            frameCurrentDiagnostic.SetBinding(Frame.IsVisibleProperty, "IsVisible");
            frameCurrentDiagnostic.SetDynamicResource(Frame.BorderColorProperty, Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries.Colors.BorderColorKey);
            var currentDiagnosticEditor = new Editor
            {
                IsReadOnly = true,
                AutoSize  = EditorAutoSizeOption.TextChanges,
                Text = contentResourceKey.GetClientResource(),
            };
            var trnEntry = new TrnEntry();
            currentDiagnosticEditor.FontFamily = trnEntry.FontFamily;
            currentDiagnosticEditor.FontSize = trnEntry.FontSize;

            if (currentDiagnosticEditor.Text.IsNullOrEmpty())
                currentDiagnosticEditor.SetBinding(Editor.TextProperty, "Description");
            currentDiagnosticEditor.SetBinding(Editor.TextColorProperty, "Foreground");
            frameCurrentDiagnostic.Content = currentDiagnosticEditor;
            stackLayout.Children.Add(frameCurrentDiagnostic);
        }
    }
}
