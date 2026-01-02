using System;
using Terranova.CrossPlatform.Mobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views
{
    public abstract class TrnContentPage : ContentPage
    {
        public TrnContentPage()
        {
            SetBinding(TitleProperty, new Binding(nameof(Title)));
            SetBinding(IsEnabledTrackTouchProperty, new Binding(nameof(IsEnabledTrackTouch), BindingMode.TwoWay));
            SetBinding(TouchCountProperty, new Binding(nameof(TouchCount), BindingMode.TwoWay));

            Content = new ActivityIndicator
            {
                IsRunning = true,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };

            NavigationPage.SetBackButtonTitle(this, string.Empty);
        }

        public void Load()
        {
            try
            {
                OnInitializeComponent();
                OnCreateControls();
            }
            catch (Exception ex)
            {
                UnitOfWork?.Logger?.WriteTrace(ex);
                throw;
            }
        }

        protected abstract void OnInitializeComponent();

        protected virtual void OnClearControls()
        {
        }

        protected virtual void OnCreateControls()
        {
        }

        protected override void OnAppearing()
        {
            //UnitOfWork?.Logger?.LogPageNavigation(Navigation);

            base.OnAppearing();
        }

        ITrnUpdateAware _refreshContext;
        protected override void OnBindingContextChanged()
        {
            if (_refreshContext is not null)
            {
                _refreshContext.RefreshView -= OnRefreshViewRequested;
                _refreshContext = null;
            }
            if (BindingContext is ITrnUpdateAware)
            {
                _refreshContext = (ITrnUpdateAware)BindingContext;
                _refreshContext.RefreshView += OnRefreshViewRequested;
            }
        }

        protected virtual void OnRefreshViewRequested(object sender, EventArgs e)
        {
        }

        protected override bool OnBackButtonPressed()
        {
            return !BindingContext.RequestGoBack();
        }

        public static readonly BindableProperty IsEnabledTrackTouchProperty = BindableProperty.Create(nameof(IsEnabledTrackTouch), typeof(bool),
            typeof(TrnContentPage), false, defaultBindingMode: BindingMode.TwoWay);

        public static readonly BindableProperty TouchCountProperty = BindableProperty.Create(nameof(TouchCount), typeof(int),
            typeof(TrnContentPage), 0, defaultBindingMode: BindingMode.TwoWay);

        public bool IsEnabledTrackTouch
        {
            get => (bool)GetValue(IsEnabledTrackTouchProperty);
            set => SetValue(IsEnabledTrackTouchProperty, value);
        }

        public int TouchCount
        {
            get => (int)GetValue(TouchCountProperty);
            set => SetValue(TouchCountProperty, value);
        }

        public new ITrnViewModel BindingContext
        {
            get => ((ITrnViewModel)base.BindingContext);
            set => base.BindingContext = value;
        }

        public ITrnMobileUnitOfWork UnitOfWork => BindingContext?.UnitOfWork;
    }

    public abstract class TrnContentPage<TViewModel, TUnitOfWork> : TrnContentPage
        where TViewModel : ITrnViewModel<TUnitOfWork>
        where TUnitOfWork : ITrnMobileUnitOfWork
    {
        public new TViewModel BindingContext
        {
            get => ((TViewModel)base.BindingContext);
            set => base.BindingContext = value;
        }

        public new TUnitOfWork UnitOfWork => BindingContext is not null ? BindingContext.UnitOfWork : default;
    }
}