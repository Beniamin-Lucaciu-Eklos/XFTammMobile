using System;
using UIKit;

namespace Terranova.CrossPlatform.Mobile.iOS.Toast
{
    /// <summary>
    /// Simple fade in/out toast animator
    /// </summary>
    public class TrniOSToastFadeAnimator : TrniOSToastAnimator
    {
        public override double AnimationDuration => 0.3;

        public override void AnimateShow(TrniOSToastView toastView)
        {
            toastView.Alpha = 0;
            UIView.Animate(AnimationDuration, 0, UIViewAnimationOptions.CurveEaseOut, () =>
            {
                toastView.Alpha = 1;
            }, null);
        }

        public override void AnimateHide(TrniOSToastView toastView, Action completion)
        {
            toastView.Alpha = 1;
            UIView.Animate(AnimationDuration, 0, UIViewAnimationOptions.CurveEaseIn, () =>
            {
                toastView.Alpha = 0;
            }, completion);
        }
    }
}
