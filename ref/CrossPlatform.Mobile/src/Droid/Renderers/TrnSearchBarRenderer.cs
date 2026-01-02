using Android.Content;
using Android.Widget;
using Terranova.CrossPlatform.Mobile.Droid.Renderers;
using Xamarin.Forms;
using Xamarin.Forms.Platform.Android;

[assembly: ExportRenderer(typeof(SearchBar), typeof(TrnSearchBarRenderer))]
namespace Terranova.CrossPlatform.Mobile.Droid.Renderers
{
    //TMBL DAN
    public class TrnSearchBarRenderer : SearchBarRenderer
    {
        public TrnSearchBarRenderer(Context context)
            : base(context)
        {
        }

        protected override void OnElementChanged(ElementChangedEventArgs<SearchBar> e)
        {
            base.OnElementChanged(e);

            if (Control is not null)
            {
                RemoveSearchMagIconFromSearchBar();
                RemoveUnderlineFromSearchBar();
            }
        }

        private void RemoveSearchMagIconFromSearchBar()
        {
            int magId = Control.Resources.GetIdentifier("android:id/search_mag_icon", null, null);
            ImageView magImage = Control.FindViewById<ImageView>(magId);
            magImage.LayoutParameters = new LinearLayout.LayoutParams(0, 0);
        }

        private void RemoveUnderlineFromSearchBar()
        {
            int searchPlateId = Control.Resources.GetIdentifier("android:id/search_plate", null, null);
            Android.Views.View searchPlateView = Control.FindViewById(searchPlateId);
            searchPlateView.SetBackgroundColor(Color.White.ToAndroid());
        }
    }
}