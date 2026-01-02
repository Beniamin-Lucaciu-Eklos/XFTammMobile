using Android.App;
using Android.Content;
using Android.OS;
using Android.Views;
using Android.Widget;
using System;
using System.Collections.Generic;
using TammMobile.Core.App;
using Terranova.CrossPlatform.Core.Abstractions;
using Xamarin.Essentials;

namespace TAMMMobile.Diagnostics
{
    [Activity(Label = "@string/app_name")]
    public class LogFileAnalyserActivity : global::Xamarin.Forms.Platform.Android.FormsAppCompatActivity
    {
        private TextView _logFilePath;
        private Button _btBrowseLogFile;
        private Button _btStartProcess;
        private ListView _listViewResults;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            SetContentView(Resource.Layout.activity_log_file_analyser);

            var toolbar = FindViewById<AndroidX.AppCompat.Widget.Toolbar>(Resource.Id.toolbar);
            SetSupportActionBar(toolbar);

            _btBrowseLogFile = FindViewById<Button>(Resource.Id.btnBrowseLogFile);
            _btBrowseLogFile.Click += BrowseLogFile_Click;

            _btStartProcess = FindViewById<Button>(Resource.Id.btnStartProcess);
            _btStartProcess.Click += StartProcess_Click;

            _logFilePath = FindViewById<TextView>(Resource.Id.logFilePath);

            _listViewResults = FindViewById<ListView>(Resource.Id.listViewResults);
        }

        private async void BrowseLogFile_Click(object sender, EventArgs e)
        {
            _btBrowseLogFile.Enabled = false;
            _btStartProcess.Enabled = false;

            try
            {
                var options = new PickOptions
                {
                    PickerTitle = Resources.GetString(Resource.String.message_ask_for_file),
                };

                var result = await FilePicker.PickAsync(options);
                if (result != null)
                {
                    _logFilePath.Text = result.FullPath;
                    _btStartProcess.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                this.ShowMessage($"{nameof(LogFileAnalyserActivity)} BrowseLogFile_Click => {ex.Message}");
            }
            finally
            {
                _btBrowseLogFile.Enabled = true;
            }
        }  

        private async void StartProcess_Click(object sender, EventArgs e)
        {
            _btStartProcess.Enabled = false;
            _btBrowseLogFile.Enabled = false;
            try
            {
                if (!_logFilePath.Text.IsNullOrWhiteSpace())
                {
                    var appToAppIncomingDatas = await TammMobileLogReader.FilterOnlyAppToAppIncomingDatasAsync(_logFilePath.Text);
                    List<string> appToAppIncomingDataJsonResults = new List<string>();
                    foreach (var appToAppIncomingData in appToAppIncomingDatas)
                    {
                        TrnJsonSettings settings = TrnJsonSettings.ForLog;
                        string jsonIncomingData = appToAppIncomingData?.SerializeAsJson(settings);
                        appToAppIncomingDataJsonResults.Add(jsonIncomingData);
                    }

                    JsonResultsAdapter jsonResultsAdapter = new JsonResultsAdapter(this, appToAppIncomingDataJsonResults);
                    jsonResultsAdapter.SelectedItemPassToOutcomingBuilder_Clicked += SelectedItemPassToAppToAppIncomingDataBuilder_Clicked;
                    _listViewResults.Adapter = jsonResultsAdapter;
                }
            }
            catch (Exception ex)
            {
                this.ShowMessage($"{ nameof(LogFileAnalyserActivity)} StartProcess_Click => {ex.Message}");
            }
            finally
            {
                _btStartProcess.Enabled = true;
                _btBrowseLogFile.Enabled = true;
            }
        }

        private class JsonResultEventArgs : EventArgs
        {
            public JsonResultEventArgs(string json)
            {
                Json = json;
            }

            public string Json { get; protected set; }
        }

        private class JsonResultsAdapter : ArrayAdapter<string>
        {
            public event EventHandler<JsonResultEventArgs> SelectedItemPassToOutcomingBuilder_Clicked;

            public JsonResultsAdapter(Android.Content.Context context, List<string> jsonResults)
                : base(context, Resource.Layout.selectable_jsonResult_item, jsonResults)
            {
            }

            private class ViewHolder : Java.Lang.Object
            {
                public event EventHandler<JsonResultEventArgs> ButtonPassAppToAppIncomingDataBuilderActivityClicked;
                public ViewHolder(View view)
                {
                    JsonResultTextView = view.FindViewById<TextView>(Resource.Id.text_jsonresult_item);
                    ButtonPassToOutcomingBuilderEditor = view.FindViewById<Button>(Resource.Id.button_pass_to_outcomingBuilderEditor_activity);
                    ButtonPassToOutcomingBuilderEditor.Click += ButtonPassToAppToAppIncomingDataBuilderEditor_Click;
                }

                private void ButtonPassToAppToAppIncomingDataBuilderEditor_Click(object sender, EventArgs e)
                {
                    ButtonPassAppToAppIncomingDataBuilderActivityClicked?.Invoke(this, new JsonResultEventArgs(JsonResultTextView.Text));
                }

                public TextView JsonResultTextView { get; protected set; }
                public Button ButtonPassToOutcomingBuilderEditor { get; protected set; }
            }

            public override View GetView(int position, View convertView, ViewGroup parent)
            {
                ViewHolder viewHolder;

                if (convertView == null)
                {
                    convertView = LayoutInflater.From(Context).Inflate(Resource.Layout.selectable_jsonResult_item, parent, false);
                    viewHolder = new ViewHolder(convertView);
                    convertView.Tag = viewHolder;
                }
                else
                {
                    viewHolder = (ViewHolder)convertView.Tag;
                }

                string currentItem = GetItem(position);

                viewHolder.JsonResultTextView.Text = currentItem;
                viewHolder.ButtonPassAppToAppIncomingDataBuilderActivityClicked += ButtonPassToAppToAppIncomingDataBuilderActivity_Clicked;

                return convertView;
            }

            private void ButtonPassToAppToAppIncomingDataBuilderActivity_Clicked(object sender, JsonResultEventArgs e)
            {
                SelectedItemPassToOutcomingBuilder_Clicked?.Invoke(sender, e);
            }
        }

        private void SelectedItemPassToAppToAppIncomingDataBuilder_Clicked(object sender, JsonResultEventArgs e)
        {
            Intent intent = new Intent(this, typeof(AppToAppIncomingDataBuilderEditorActivity));
            intent.PutExtra(nameof(AppToAppIncomingData), e?.Json);
            StartActivity(intent);
        }
    }
}