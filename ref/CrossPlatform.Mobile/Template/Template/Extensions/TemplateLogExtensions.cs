using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Core.Abstractions.Tap;

namespace Terranova.CrossPlatform.Mobile.Template
{
    public enum TemplateLogCategory
    {
        Unknown,
        ApplicationStart,
        DatabaseCheck,
        SynchronizationWithServer,
        SecurityKeys,
        ConfigurationCheck,
        Login,
        ThirdParty,
        ThirdPartySMPR,
        UploadActivities,
        DownloadActivities,
    }

    public enum TemplateLogDetail
    {
        Unknown,
        Start,
        Step,
        End,
        Request,
        Response,
        Download,
        Upload,
    }

    public class TemplateLogEntry : TrnLogEntry
    {
        public TemplateLogEntry()
        {
        }

        public TemplateLogEntry(TemplateLogCategory category, TemplateLogDetail? detail = null, TrnLogEntryResult? result = null,
                            string message = null, object payload = null)
        {
            Cat = category;
            Det = detail;
            Res = result;
            Msg = message;
            SetPld(payload);
        }

        public new TemplateLogCategory? Cat { get; set; }

        protected override string GetCat() => Cat?.ToString();

        public new TemplateLogDetail? Det { get; set; }

        protected override string GetDet() => Det?.ToString();

        public new object Pld { get => base.Pld; set => SetPld(value); }
    }

    public static class TemplateLogExtensions
    {
        public static string WriteEntry(this ITrnLogger logger, TemplateLogCategory category, TemplateLogDetail? detail, TrnLogEntryResult? result = null, string message = null, object payload = null)
        {
            return logger.WriteEntry(new TemplateLogEntry(category, detail, result, message, payload));
        }

        public static string WriteEntry<T>(this ITrnLogger logger, TemplateLogCategory category, TemplateLogDetail detail, TrnTaskOutcome<T> taskOutcome, string message = null)
        {
            if (taskOutcome.IsSuccess)
                return logger.WriteEntry(new TemplateLogEntry(category, detail, TrnLogEntryResult.Success, message));
            else
                return logger.WriteEntry(new TemplateLogEntry(category, detail, TrnLogEntryResult.Fail, taskOutcome.Exception?.Message));
        }

        public static string WriteApplicationStart(this ITrnLogger logger, ITrnAppVersion version, string mode)
        {
            var payload = new { Version = version.FullVersion, Mode = mode };
            return logger.WriteEntry(new TemplateLogEntry(TemplateLogCategory.ApplicationStart, null, null, null, payload));
        }
    }
}