using Android.App;
using Android.Content;
using Xunit;

namespace TammMobile.Tests.Droid.AquoEv
{
    public class AquoEvTester
    {
        private Intent GetDefaultIntent()
        {
            var intent = new Intent(Application.Context, typeof(AquoEvActivity));
            intent.AddFlags(ActivityFlags.NewTask);
            return intent;
        }

        [Fact]
        public void TestAppAquoEv()
        {
            var intent = GetDefaultIntent().PutExtra("test", "TestApp");

            Application.Context.StartActivity(intent);
        }

        [Fact]
        public void ConnectionAquoEv()
        {
            var intent = GetDefaultIntent().PutExtra("test", "Connection");

            Application.Context.StartActivity(intent);
        }

        [Fact]
        public void St25ChannelCreateAquoEv()
        {
            var intent = GetDefaultIntent().PutExtra("test", "St25Channel");

            Application.Context.StartActivity(intent);
        }

        [Fact]
        public void SsmChannelCreateAquoEv()
        {
            var intent = GetDefaultIntent().PutExtra("test", "SsmChannel");

            Application.Context.StartActivity(intent);
        }

        [Fact]
        public void SsmDisgnosticCmdAquoEv()
        {
            var intent = GetDefaultIntent().PutExtra("test", "SsmDiagnostic");

            Application.Context.StartActivity(intent);
        }

        [Fact]
        public void SsmValveCmdAquoEv()
        {
            var intent = GetDefaultIntent().PutExtra("test", "SsmValveCmd");

            Application.Context.StartActivity(intent);
        }
    }
}