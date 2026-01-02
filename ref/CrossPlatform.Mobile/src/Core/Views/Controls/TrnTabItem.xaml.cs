using System;
using System.Runtime.CompilerServices;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.App;
using Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    public partial class TrnTabItem : TrnContentView
    {
        public TrnTabItem()
        {
        }

        protected override void OnInitializeComponent()
        {
            InitializeComponent();

            GestureRecognizers.Add(new TapGestureRecognizer() { Command = new Command(OnClicked) });

            AssignTextAndUnderlineColors();
        }

        private TrnTab TabViewParent => FindParent<TrnTab>(this);

        public static readonly BindableProperty HeaderProperty = BindableProperty.Create(nameof(Header), typeof(object), typeof(TrnTabItem));
        public static readonly BindableProperty HeaderTemplateProperty = BindableProperty.Create(nameof(HeaderTemplate), typeof(ControlTemplate), typeof(TrnTabItem), default(ControlTemplate));
        public static readonly BindableProperty IsSelectedProperty = BindableProperty.Create(nameof(IsSelected), typeof(bool), typeof(TrnTabItem), default(bool), propertyChanged: (b, o, n) => ((TrnTabItem)b).OnIsSelectedPropertyChanged((bool)n));
        public static readonly BindableProperty HeaderStyleProperty = BindableProperty.Create(nameof(HeaderStyle), typeof(Style), typeof(TrnTabItem), default(Style));

        public static readonly BindableProperty HeaderLabelTextColorProperty = BindableProperty.Create(nameof(HeaderLabelTextColor), typeof(Color), typeof(TrnTabItem), new Label().TextColor);
        public static readonly BindableProperty UnderlineSelectedBackgroundColorProperty = BindableProperty.Create(nameof(UnderlineSelectedBackgroundColor), typeof(Color), typeof(TrnTabItem), Colors.Instance.TabItemSelectedColor);
        public static readonly BindableProperty DisabledTextColorProperty = BindableProperty.Create(nameof(DisabledTextColor), typeof(Color), typeof(TrnTabItem), Colors.Instance.TabItemDisabledTextColor);

        public static readonly BindableProperty HeaderTextSelectedColorProperty
            = BindableProperty.Create(nameof(HeaderTextSelectedColor), typeof(Color), typeof(TrnTabItem), Color.Transparent);
        public static readonly BindableProperty UnderlineBackgroundColorProperty =
            BindableProperty.Create(nameof(UnderlineBackgroundColor), typeof(Color), typeof(TrnTabItem), Color.Transparent);

        public object Header
        {
            get { return GetValue(HeaderProperty); }
            set { SetValue(HeaderProperty, value); }
        }

        public Style HeaderStyle
        {
            get { return (Style)GetValue(HeaderStyleProperty); }
            set { SetValue(HeaderStyleProperty, value); }
        }

        public ControlTemplate HeaderTemplate
        {
            get { return (ControlTemplate)GetValue(HeaderTemplateProperty); }
            set { SetValue(HeaderTemplateProperty, value); }
        }

        public bool IsSelected
        {
            get { return (bool)GetValue(IsSelectedProperty); }
            set { SetValue(IsSelectedProperty, value); }
        }

        public Color HeaderLabelTextColor
        {
            get { return (Color)GetValue(HeaderLabelTextColorProperty); }
            set { SetValue(HeaderLabelTextColorProperty, value); }
        }

        public Color UnderlineSelectedBackgroundColor
        {
            get { return (Color)GetValue(UnderlineSelectedBackgroundColorProperty); }
            set { SetValue(UnderlineSelectedBackgroundColorProperty, value); }
        }

        public Color DisabledTextColor
        {
            get { return (Color)GetValue(DisabledTextColorProperty); }
            set { SetValue(DisabledTextColorProperty, value); }
        }

        public Color HeaderTextSelectedColor
        {
            get { return (Color)GetValue(HeaderTextSelectedColorProperty); }
            set { SetValue(HeaderTextSelectedColorProperty, value); }
        }

        public Color UnderlineBackgroundColor
        {
            get { return (Color)GetValue(UnderlineBackgroundColorProperty); }
            set { SetValue(UnderlineBackgroundColorProperty, value); }
        }

        internal void SetIsSelected(bool isSelected)
        {
            try
            {
                SetValueFromRenderer(IsSelectedProperty, isSelected);
            }
            catch (Exception ex)
            {
                TrnMobileApplication.Current.Logger.WriteError(ex);
                throw;
            }
        }

        private void OnIsSelectedPropertyChanged(bool isSelected)
        {
            try
            {
                if (isSelected)
                    TabViewParent?.UpdateSelectedTabItem(this);
            }
            catch (Exception ex)
            {
                TrnMobileApplication.Current.Logger.WriteError(ex);
                throw;
            }
        }

        private void OnClicked()
        {
            try
            {
                SetIsSelected(true);
            }
            catch (Exception ex)
            {
                TrnMobileApplication.Current.Logger.WriteError(ex);
                throw;
            }
        }

        protected override void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            base.OnPropertyChanged(propertyName);

            if (propertyName == IsEnabledProperty.PropertyName
               || propertyName == IsSelectedProperty.PropertyName
               || propertyName == HeaderLabelTextColorProperty.PropertyName
               || propertyName == DisabledTextColorProperty.PropertyName
               || propertyName == UnderlineSelectedBackgroundColorProperty.PropertyName)
            {
                AssignTextAndUnderlineColors();
            }
        }

        private void AssignTextAndUnderlineColors()
        {
            if (!IsEnabled)
            {
                HeaderTextSelectedColor = DisabledTextColor;
                UnderlineBackgroundColor = DisabledTextColor;
            }
            else
            {
                HeaderTextSelectedColor = HeaderLabelTextColor;
                UnderlineBackgroundColor = IsSelected ? UnderlineSelectedBackgroundColor : HeaderLabelTextColor;
            }
        }

        private static TElement FindParent<TElement>(Element child)
             where TElement : Element
        {
            try
            {
                while (child.Parent is not null)
                {
                    if (child.Parent is TElement parent)
                        return parent;
                    child = child.Parent;
                }

                return null;
            }
            catch (Exception ex)
            {
                TrnMobileApplication.Current.Logger.WriteError(ex);
                throw;
            }
        }
    }
}