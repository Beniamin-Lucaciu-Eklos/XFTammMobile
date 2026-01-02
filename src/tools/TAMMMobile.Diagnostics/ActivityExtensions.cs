using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TAMMMobile.Diagnostics
{
    public static class ActivityExtensions
    {
        public static void ShowMessage(this Activity activity, string message)
        {
            var builder = new AlertDialog.Builder(activity);
            builder.SetPositiveButton(Resource.String.general_ok, (s, e) => { });
            builder.SetMessage(message);
            builder.Create().Show();
        }
    }
}