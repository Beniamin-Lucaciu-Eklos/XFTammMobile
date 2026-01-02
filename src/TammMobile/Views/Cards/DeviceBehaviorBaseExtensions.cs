using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards
{
    public static class DeviceBehaviorExtensions
    {
        public static void SetBindingsFor(this TrnEntry trnEntry, string deviceBehaviorViewModel)
        {
            trnEntry.SetBinding(BindableObject.BindingContextProperty, deviceBehaviorViewModel);
            trnEntry.SetBinding(TrnEntry.TextProperty, "Description");
            trnEntry.SetBinding(TrnEntry.EntryBackgroundColorProperty, "Background");
            trnEntry.SetBinding(TrnEntry.EntryTextColorProperty, "Foreground");
            trnEntry.SetBinding(VisualElement.IsVisibleProperty, "IsVisible");
        }

        public static void AppendWithCurrentDiagnosticsWithFrameEditor(this StackLayout stackLayout,
            string bindingPath,
            string text)
        {
            Frame frameCurrentDiagnostic = new Frame
            {
                Padding = new Thickness(6),
                CornerRadius = 4,
                HasShadow = false
            };
            frameCurrentDiagnostic.SetBinding(BindableObject.BindingContextProperty, bindingPath);
            frameCurrentDiagnostic.SetBinding(VisualElement.BackgroundColorProperty, "Background");
            frameCurrentDiagnostic.SetBinding(VisualElement.IsVisibleProperty, "IsVisible");
            frameCurrentDiagnostic.SetDynamicResource(Frame.BorderColorProperty, Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries.Colors.BorderColorKey);
            var currentDiagnosticEditor = new Editor
            {
                IsReadOnly = true,
                AutoSize = EditorAutoSizeOption.TextChanges,
                Text = text,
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
