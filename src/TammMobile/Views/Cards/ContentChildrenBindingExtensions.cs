using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Converters;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards
{
    public static class ContentChildrenBindingExtensions
    {
        public static void FillWithSwitchAndEntry(this Layout<View> content,
            string header,
            string bindingPathForSwitchToggle,
            string bindingPathForEntry,
            string textHeader,
            string bindingPathForEntryIsVisible,
            int entryMaxLength,
            bool entryIsEditableInverted = false)
         => FillWithSwitchAndEntry(content,
             header,
             bindingPathForSwitchToggle,
             bindingPathForEntry,
             textHeader,
             bindingPathForEntryIsVisible,
             entryMaxLength, entryIsEditableInverted, TrnValidatedEntry.TextProperty);

        public static void FillWithSwitchAndEntry(this Layout<View> content,
            string header,
            string bindingPathForSwitchToggle,
            string bindingPathForEntry,
            string textHeader,
            string bindingPathForEntryIsVisible,
            int entryMaxLength,
            bool entryIsEditableInverted,
            BindableProperty entryTextBindableProperty)
        {
            TrnValidatedSwitch trnValidatedSwitch = new TrnValidatedSwitch
            {
                Header = header,
                ValidationPath = bindingPathForSwitchToggle
            };
            trnValidatedSwitch.SetBinding(TrnValidatedSwitch.IsToggledProperty, bindingPathForSwitchToggle);
            content.Children.Add(trnValidatedSwitch);

            var entry = new TrnValidatedEntry
            {
                Header = textHeader,
                HorizontalOptions = LayoutOptions.StartAndExpand,
                MaxLength = entryMaxLength,
                ValidationPath = bindingPathForEntry,              
            };
            if (textHeader.IsNullOrWhiteSpace())
            {
                entry.RowSpacing = 0;
                entry.ColumnSpacing = 0;
                entry.RowDefinitions.RemoveAt(0);
                entry.RowDefinitions.Insert(0, new RowDefinition { Height = new GridLength(0) });
            }

            entry.SetBinding(entryTextBindableProperty, bindingPathForEntry);
            entry.SetBinding(TrnValidatedEntry.IsEditableProperty, bindingPathForSwitchToggle, 
                converter: entryIsEditableInverted ? new TrnInverseBoolConverter() : null);
            if (!bindingPathForEntryIsVisible.IsNullOrWhiteSpace())
                entry.SetBinding(TrnValidatedEntry.IsVisibleProperty, bindingPathForEntryIsVisible);

            content.Children.Add(entry);
        }
    }
}
