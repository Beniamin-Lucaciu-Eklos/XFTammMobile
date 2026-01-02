using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace TammMobile.Core.UIHelpers
{
    public static class AppResourcesHelper
    {
        public static Color GetColor(string resourceKey) => (Color)Application.Current.Resources[resourceKey];
    }
}
