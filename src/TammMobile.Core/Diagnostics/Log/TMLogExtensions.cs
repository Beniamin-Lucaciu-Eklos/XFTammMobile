using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Core.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;

namespace TammMobile.Core.Diagnostics;

public enum TMLogTagCategoryKind
{
}

public static class TMLogTagExtensions
{
    //public static ireadonly

    public static ITrnLogMessageBuilder AddTag(this ITrnLogMessageBuilder builder, TMLogTag tag)
    {
        return builder.AddTag(tag.ToString().ToKVPair().ToString());
    }
}

public enum TMLogDetail
{
    Unknown,
    Start,
    Step,
    Stop,
    Request,
    Response,
    Download,
    Upload,
}

public class TMLogEntry : TrnLogEntry
{
    public TMLogEntry()
    {
    }

    public TMLogEntry(TMLogDetail? detail = null, TrnLogEntryResult? result = null,
                        string message = null, object payload = null, params string[] tags)
    {
        Cat = null;
        Det = detail;
        Res = result;
        Msg = message;
        SetPld(payload);
        Tags.AddRange(tags?.Select(x => $"{TrnSeparators.LogTagPrefix}{x}"));
    }

    public new TMLogDetail? Det
    {
        get => base.Det.TryParseAsEnum<TMLogDetail>();
        set => base.Det = value?.ToString();
    }

    public new object Pld { get => base.Pld; set => SetPld(value); }
}

public static class TMLogExtensions
{
    public static string WriteTrace(this ITrnLogger logger, string message, params string[] tags)
    {
        return logger.WriteTrace(b => b.Add(message).AddTags(tags));
    }

    public static string WriteEntry(this ITrnLogger logger, string tag, TMLogDetail? detail, Exception ex, object payload = null)
    {
        return logger.WriteEntry(new TMLogEntry(detail, TrnLogEntryResult.Fail, logger.GetExceptionDetailsMessage(ex), payload, tag));
    }

    public static string WriteEntry(this ITrnLogger logger, string tag, TMLogDetail? detail, TrnLogEntryResult? result = null, string message = null, object payload = null)
    {
        return logger.WriteEntry(new TMLogEntry(detail, result, message, payload, tag));
    }

    public static string WriteEntry<T>(this ITrnLogger logger, string tag, TMLogDetail detail, TrnTaskOutcome<T> taskOutcome, string message = null)
    {
        if (taskOutcome.IsSuccess)
            return logger.WriteEntry(new TMLogEntry(detail, TrnLogEntryResult.Success, message, null, tag));
        else
            return logger.WriteEntry(new TMLogEntry(detail, TrnLogEntryResult.Fail, taskOutcome.Exception?.Message, null, tag));
    }

    public static ITrnActivity Tracing(this ITrnLogger logger, string tag)
    {
        var activity = new TMLogActivity(tag, logger);

        activity.Start();

        return activity;
    }

    public static string Trace<T>(this ITrnActivity activity,
                                    TMLogDetail detail,
                                    TrnTaskOutcome<T> taskOutcome,
                                    string message)
    {
        return WriteEntry(activity.Logger, TMLogTag.None, detail, taskOutcome, message);
    }

    public static string Trace(this ITrnActivity activity, TMLogDetail detail, string message)
    {
        return activity.Logger.WriteEntry(new TMLogEntry(detail, null, message));
    }

    public static string TraceDownloadActivities(this ITrnActivity activity,
                                                    TMLogDetail detail,
                                                    TrnLogEntryResult? result,
                                                    IEnumerable<DbWorkForceActivity> activitiesOutcome)
    {
        return activity.Logger.WriteEntry(TMLogTag.DownloadActivities, detail, result, null, activitiesOutcome?.Select(x => x.ExternalId)?.ToList());
    }

    public static string TraceDownloadActivities(this ITrnActivity activity,
                                                    TMLogDetail detail,
                                                    TrnLogEntryResult result,
                                                    IEnumerable<WorkForceOrderV1> workorders)
    {
        return activity.Logger.WriteEntry(new TMLogEntry(detail, result, null, workorders?.Select(x => x.ExternalId)?.ToList(), TMLogTag.DownloadActivities));
    }

    public static string TraceUploadActivities(this ITrnActivity activity,
                                                TMLogDetail detail,
                                                TrnLogEntryResult? result,
                                                IEnumerable<DbWorkForceActivity> activitiesOutcome)
    {
        return activity.Logger.WriteEntry(TMLogTag.UploadActivities, detail, result, null, activitiesOutcome?.Select(x => x.ExternalId)?.ToList());
    }

    public static string TraceDownloadWfmMassiveWorkForceDataReadingOrders(this ITrnLogger logger, TMLogDetail detail, TrnLogEntryResult? result = null,
                                                   IEnumerable<WfmMassiveWorkForceDataReadingOrderV1> activities = null)
    {
        return logger.WriteEntry(TMLogTag.DownloadActivities, detail, result, null, activities?.Select(x => x.ExternalId)?.ToList());
    }

    public static string TraceWfmWorkForceDataReadingOrders(this ITrnLogger logger, TMLogDetail detail, TrnLogEntryResult? result = null,
                                                  IEnumerable<WfmWorkForceDataReadingOrderV1> activities = null)
    {
        return logger.WriteEntry(TMLogTag.DownloadActivities, detail, result, null, activities?.Select(x => x.Id)?.ToList());
    }
}