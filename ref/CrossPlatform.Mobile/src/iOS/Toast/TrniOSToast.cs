using System;
using UIKit;

namespace Terranova.CrossPlatform.Mobile.iOS.Toast
{
    public class TrniOSToast
    {
        public string Message { get; protected set; }
        public string Title { get; protected set; }
        public double Duration { get; protected set; } = TrniOSToastDuration.Regular;
        public TrniOSToastPosition Position { get; protected set; } = TrniOSToastPosition.Bottom;
        public bool ShowShadow { get; protected set; } = true;
        public bool ProgressIndicator { get; protected set; }
        public Func<TrniOSToast, TrniOSToastView> ToastViewFactory { get; protected set; }
        public UIViewController ParentController { get; protected set; }
        public bool BlockTouches { get; protected set; }
        public bool AutoDismiss { get; protected set; } = true;
        public string DismissButtonTitle { get; protected set; } = "Dismiss";
        public Action DismissCallback { get; protected set; }

        public TrniOSToastAppearance Appearance { get; protected set; }
        private static TrniOSToastAppearance _globalAppearance = new TrniOSToastAppearance();
        public static TrniOSToastAppearance GlobalAppearance
        {
            get => _globalAppearance;
            set => _globalAppearance = value ??
                throw new ArgumentException("GlobalAppearance can't be null");
        }

        public TrniOSToastLayout Layout { get; protected set; }
        private static TrniOSToastLayout _globalLayout = new TrniOSToastLayout();
        public static TrniOSToastLayout GlobalLayout
        {
            get => _globalLayout;
            set => _globalLayout = value ??
                throw new ArgumentException("GlobalLayout can't be null");
        }

        public TrniOSToastAnimator Animator { get; protected set; }
        private static TrniOSToastAnimator _globalAnimator = new TrniOSToastFadeAnimator();
        public static TrniOSToastAnimator GlobalAnimator
        {
            get => _globalAnimator;
            set => _globalAnimator = value ??
                throw new ArgumentException("GlobalAnimator can't be null");
        }

        protected TrniOSToastView ToastView { get; set; }

        private TrniOSToast()
        {
        }

        /// <summary>
        /// Creates Toast object with provided title
        /// </summary>
        public static TrniOSToast MakeToast(string message)
        {
            var toast = new TrniOSToast
            {
                Message = message
            };
            return toast;
        }

        /// <summary>
        /// Helper method that creates a toast and immediately shows it.
        /// </summary>
        public static TrniOSToast ShowToast(string message)
        {
            var toast = new TrniOSToast
            {
                Message = message
            };
            toast.Show();

            return toast;
        }

        /// <summary>
        /// Helper method that creates a toast and immediately shows it.
        /// </summary>
        public static TrniOSToast ShowToast(string message, string title)
        {
            var toast = new TrniOSToast
            {
                Message = message,
                Title = title
            };
            toast.Show();

            return toast;
        }

        /// <summary>
        /// Helper method that creates a progress indicator (spinner)
        /// without any text and immediately shows it.
        /// </summary>
        public static TrniOSToast ShowProgressIndicator(TrniOSToastPosition position = TrniOSToastPosition.Bottom)
        {
            var toast = new TrniOSToast
            {
                Message = null,
                Title = null,
                Position = position,
                ProgressIndicator = true
            };
            toast.Show();

            return toast;
        }

        /// <summary>
        /// Sets the message of the toast
        /// </summary>
        public TrniOSToast SetMessage(string message)
        {
            Message = message;
            return this;
        }

        /// <summary>
        /// Sets the title of the toast
        /// </summary>
        public TrniOSToast SetTitle(string title)
        {
            Title = title;
            return this;
        }

        /// <summary>
        /// Sets the position of the toast
        /// </summary>
        public TrniOSToast SetPosition(TrniOSToastPosition position)
        {
            Position = position;
            return this;
        }

        /// <summary>
        /// Sets the duration of the toast
        /// </summary>
        public TrniOSToast SetDuration(double duration)
        {
            Duration = duration;
            return this;
        }

        /// <summary>
        /// Sets whether shadow should be drawn behind the frame of the toast
        /// </summary>
        public TrniOSToast SetShowShadow(bool show)
        {
            ShowShadow = show;
            return this;
        }

        /// <summary>
        /// Sets whether shadow should be drawn behind the frame of the toast
        /// </summary>
        public TrniOSToast SetProgressIndicator(bool progress)
        {
            ProgressIndicator = progress;
            return this;
        }

        /// <summary>
        /// Sets the toast view factory.
        /// View returned by this action will be used for presentation.
        /// </summary>
        public TrniOSToast SetToastViewFactory(Func<TrniOSToast, TrniOSToastView> toastViewFactory)
        {
            ToastViewFactory = toastViewFactory;
            return this;
        }

        /// <summary>
        /// Sets the appearance.
        /// </summary>
        public TrniOSToast SetAppearance(TrniOSToastAppearance appearance)
        {
            Appearance = appearance ?? throw new ArgumentNullException(nameof(appearance));
            return this;
        }

        /// <summary>
        /// Sets the layout.
        /// </summary>
        public TrniOSToast SetLayout(TrniOSToastLayout layout)
        {
            Layout = layout ?? throw new ArgumentNullException(nameof(layout));
            return this;
        }

        /// <summary>
        /// Sets the animator.
        /// </summary>
        public TrniOSToast SetAnimator(TrniOSToastAnimator animator)
        {
            Animator = animator ?? throw new ArgumentNullException(nameof(animator));
            return this;
        }

        /// <summary>
        /// Sets the parent controller.
        /// Toast will be presented inside this controller instead of being added to KeyWindow.
        /// Layout guides will be taken into account when displaying toast.
        /// </summary>
        public TrniOSToast SetParentController(UIViewController controller)
        {
            ParentController = controller;
            return this;
        }

        /// <summary>
        /// If this is true touches on the toast will not be passed through to underlying layer.
        /// </summary>
        public TrniOSToast SetBlockTouches(bool blockTouches)
        {
            BlockTouches = blockTouches;
            return this;
        }

        /// <summary>
        /// If this is true toast will not be dismissed until user action is taken.
        /// Setting this to false will set <see cref="BlockTouches"/> to true so that the dismiss button is clickable.
        /// </summary>
        public TrniOSToast SetAutoDismiss(bool autoDismiss)
        {
            AutoDismiss = autoDismiss;
            if (autoDismiss == false)
                BlockTouches = true;
            return this;
        }

        /// <summary>
        /// Sets the dismiss button title.
        /// </summary>
        public TrniOSToast SetDismissButtonTitle(string title)
        {
            DismissButtonTitle = title;
            return this;
        }

        /// <summary>
        /// Sets a callback action for the dismiss button.
        /// </summary>
        public TrniOSToast SetDismissCallback(Action callback)
        {
            //DismissCallBack = callback;
            return this;
        }

        /// <summary>
        /// Presents the toast
        /// </summary>
        public TrniOSToast Show()
        {
            if (Appearance is null)
                Appearance = GlobalAppearance;

            if (Layout is null)
                Layout = GlobalLayout;

            if (Animator is null)
                Animator = GlobalAnimator;

            if (ProgressIndicator)
                AutoDismiss = false;

            ToastView = GetToastView();

            ToastView.ParentView.AddSubview(ToastView);
            ToastView.ParentView.BringSubviewToFront(ToastView);

            ToastView.Setup();

            ToastView.AnimateShow();

            if (AutoDismiss)
            {
                new TrniOSToastTimer(ToastView, Duration, () =>
                {
                    Dismiss();
                }).Start();
            }

            return this;
        }

        /// <summary>
        /// Dismisses the toast without user input.
        /// </summary>
        public void Dismiss()
        {
            ToastView?.Dismiss();
        }

        /// <summary>
        /// Returns the view of the toast that will be presented
        /// </summary>
        private TrniOSToastView GetToastView()
        {
            if (ToastViewFactory is not null)
                return ToastViewFactory(this);

            if (Title is null)
            {
                if (ProgressIndicator)
                    return new TrniOSProgressMessageToastView(this);
                else if (AutoDismiss)
                    return new TrniOSMessageToastView(this);
                else
                    return new TrniOSDismissibleMessageToastView(this);
            }
            else
            {
                if (ProgressIndicator)
                    return new TrniOSProgressTitleMessageToastView(this);
                else if (AutoDismiss)
                    return new TrniOSTitleMessageToastView(this);
                else
                    return new TrniOSDismissibleTitleMessageToastView(this);
            }
        }
    }
}
