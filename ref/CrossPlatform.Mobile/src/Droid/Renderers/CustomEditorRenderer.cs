using Android.Content;
using Terranova.CrossPlatform.Mobile.Droid.Renderers;
using Xamarin.Forms;
using Xamarin.Forms.Platform.Android;

[assembly: ExportRenderer(typeof(Editor), typeof(CustomEditorRenderer))]
namespace Terranova.CrossPlatform.Mobile.Droid.Renderers
{
    public class CustomEditorRenderer : EditorRenderer
    {
        public CustomEditorRenderer(Context context) : base(context)
        {
        }

        protected override void OnElementChanged(ElementChangedEventArgs<Editor> e)
        {
            base.OnElementChanged(e);
            if (e.OldElement is null)
            {
                //var nativeEditText = (global::Android.Widget.EditText)Control;
                //var shape = new ShapeDrawable(new Android.Graphics.Drawables.Shapes.RectShape());
                //shape.Paint.Color = Xamarin.Forms.Color.FromHex("#bbbbbb").ToAndroid();
                //shape.Paint.SetStyle(Paint.Style.Stroke);
                //shape.Paint.StrokeWidth = 8;
                //nativeEditText.Background = shape;

                Control.Background = null;

                var layoutParams = new MarginLayoutParams(Control.LayoutParameters);
                layoutParams.SetMargins(0, 0, 0, 0);
                LayoutParameters = layoutParams;
                Control.LayoutParameters = layoutParams;
                Control.SetPadding(0, 0, 0, 0);
                SetPadding(0, 0, 0, 0);
            }
        }
    }
}
