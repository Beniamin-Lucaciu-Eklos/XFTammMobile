using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Mobile.Template
{
    public enum TemplateLogTags
    {
        None,
        ApplicationStart,
        Navigation,
        Validation,
        Binding,
        TaskExecution,
        DatabaseCheck,
        SynchronizationWithServer,
        SecurityKeys,
        ConfigurationCheck,
        Login,
        DeviceDetection,
        DeviceActivity,
        DeviceIO,
        ThirdParty,
        ThirdPartySMPR,
        UploadActivities,
        DownloadActivities,
        WalkBy,
        All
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

        public TemplateLogEntry(TemplateLogTags category, TemplateLogDetail? detail = null, TrnLogEntryResult? result = null,
                            string message = null, object payload = null)
        {
            Cat = category;
            Det = detail;
            Res = result;
            Msg = message;
            SetPld(payload);
        }

        public new TemplateLogTags? Cat
        {
            get => base.Cat.TryParseAsEnum<TemplateLogTags>();
            set => base.Cat = value?.ToString();
        }

        public new TemplateLogDetail? Det
        {
            get => base.Det.TryParseAsEnum<TemplateLogDetail>();
            set => base.Det = value?.ToString();
        }

        public new object Pld { get => base.Pld; set => SetPld(value); }
    }

    public static class TMLogExtensions
    {
        public static string WriteTrace(this ITrnLogger logger, string message, params TemplateLogTags[] tags)
        {
            using (logger.IgnoringThisMethodInStack())
            {
                return logger.WriteTrace(b => b.Add(message).AddTags(tags.Select(t => t.ToString()).ToTelemData()));
            }
        }

        public static string WriteEntry(this ITrnLogger logger, TemplateLogTags category, TemplateLogDetail? detail, TrnLogEntryResult? result = null, string message = null, object payload = null)
        {
            using (logger.IgnoringThisMethodInStack())
            {
                return logger.WriteEntry(new TemplateLogEntry(category, detail, result, message, payload));
            }
        }

        public static string WriteEntry<T>(this ITrnLogger logger, TemplateLogTags category, TemplateLogDetail detail, TrnTaskOutcome<T> taskOutcome, string message = null)
        {
            using (logger.IgnoringThisMethodInStack())
            {
                if (taskOutcome.IsSuccess)
                    return logger.WriteEntry(new TemplateLogEntry(category, detail, TrnLogEntryResult.Success, message));
                else
                    return logger.WriteEntry(new TemplateLogEntry(category, detail, TrnLogEntryResult.Fail, taskOutcome.Exception?.Message));
            }
        }

      
    }
}