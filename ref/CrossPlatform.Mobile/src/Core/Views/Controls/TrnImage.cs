using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    public class TrnImage : Image
    {
        public new static readonly BindableProperty SourceProperty = BindableProperty.Create(nameof(Source), typeof(ImageSource), typeof(TrnImage), default(ImageSource), propertyChanging: null, propertyChanged: OnImageSourceChanged);

        [TypeConverter(typeof(ImageSourceConverter))]
        public new ImageSource Source
        {
            get { return (ImageSource)base.Source; }
            set
            {
                base.Source = value;
            }
        }

        private static void OnImageSourceChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var newSource = (ImageSource)newValue;
            var image = (TrnImage)bindable;

            if (Device.RuntimePlatform == Device.UWP && newSource is FileImageSource)
            {
                var source = newSource as FileImageSource;
                image.Source = new FileImageSource() { File = $"Assets/{source.File}.png" };
            }
            else
                image.Source = newSource;

        }
    }
}
