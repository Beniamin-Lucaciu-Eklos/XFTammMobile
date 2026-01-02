using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Java.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Droid.App;

public class ApplicationUpdateReceiver : BroadcastReceiver
{
    private MainActivity _activity;
    private readonly File _file;

    public ApplicationUpdateReceiver(MainActivity activity, File file)
    {
        _activity = activity;
        _file = file;
    }

    public override void OnReceive(Context context, Intent intent)
    {
        _activity.OpenDownloadedFile(_file);
        _activity.UnregisterReceiver(this);
        _activity = null;
    }
}