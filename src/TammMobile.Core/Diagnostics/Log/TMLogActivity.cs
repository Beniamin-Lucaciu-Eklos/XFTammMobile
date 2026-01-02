using System.Collections.Generic;
using System.Linq;
using TammMobile.Core.Data;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Core.Diagnostics;

public class TMLogActivity : TrnActivity
{
    public TMLogActivity(string tag, ITrnLogger logger)
        : base(tag, logger)
    {
    }

    public override TrnActivity Start()
    {
        Logger.WriteEntry(OperationName, TMLogDetail.Start);

        return base.Start();
    }

    public override void Stop()
    {
        Logger.WriteEntry(OperationName, TMLogDetail.Stop);

        base.Stop();
    }

    public string WriteDownloadActivitiesDetail(TMLogDetail detail,
                                                TrnLogEntryResult? result = null,
                                                IEnumerable<DbWorkForceActivity> activities = null)
    {
        return Logger.WriteEntry(new TMLogEntry(detail, result, null, activities?.Select(x => x.ExternalId)?.ToList(), TMLogTag.DownloadActivities));
    }
}
