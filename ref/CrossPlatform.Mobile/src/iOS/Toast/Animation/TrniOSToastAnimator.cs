using System;

namespace Terranova.CrossPlatform.Mobile.iOS.Toast
{
    /// <summary>
    /// Provides functionality for toast show and hide animations
    /// </summary>
    public abstract class TrniOSToastAnimator
    {
        public virtual double AnimationDuration
        {
            get => 0.4;
        }

        /// <summary>
        /// Start show animation
        /// </summary>
        public abstract void AnimateShow(TrniOSToastView toastView);

        /// <summary>
        /// Start hide animation. 
        /// Completion will be invoked when animation completes.
        /// </summary>
        public abstract void AnimateHide(TrniOSToastView toastView, Action completion);
    }
}
