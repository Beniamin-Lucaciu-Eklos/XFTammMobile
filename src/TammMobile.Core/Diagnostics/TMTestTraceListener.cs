#if DEBUG_TEST_FEATURES
using System.Diagnostics;
using System.Linq;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Diagnostics.Test;

namespace TammMobile.Core.Diagnostics;

public class TMTestTraceListener : TrnTestTraceListener
{
    public const string ReceiverErrorKey = "Receiver Error";
    public const string RecorderErrorKey = "Recorder Error";
    public const string ReceiverErrorDisconnectedKey = "Receiver Error Disconnected";
    public const string ReceiverFatalErrorKey = "Receiver Fatal Error";
    public const string RecorderFatalErrorKey = "Recorder Fatal Error";
    public const string ReceiverStoppedTryRestartKey = "Receiver stopped, try restart";
    public const string ImportDeviceSecurityKeysKey = "Import Security Keys";
    public const string StartReceivingKey = "Start Receiving";
    public const string StopReceivingKey = "Stop Receiving";
    public const string WalkByReceiverONKey = "WalkBy Receiver ON";
    public const string ItemReceivedKey = "Item Received";
    public const string CheckingQueueKey = "Checking Queue";
    public const string WritingItemDequeuedKey = "Writing Item Dequeued";
    public const string StoringDequeuedKey = "Storing Dequeued";
    public const string ReadingFromChannelKey = "Reading from Channel";
    public const string SkipRecordingKey = "Skip recording";
    public const string ProcessIncomingDataKey = "Process Incoming Data";
    public const string UnableToDecryptKey = "Unable to decrypt";
    public const string EnqueueforStoringKey = "Enqueue for Storing";

    public TMTestTraceListener(bool threadSafe = false, ManualResetEvent isBreakOnError = null, ManualResetEvent isBreakOnTag = null)
        : this(null, threadSafe, isBreakOnError, isBreakOnTag)
    {
    }

    public TMTestTraceListener(string name, bool threadSafe = false, ManualResetEvent isBreakOnError = null, ManualResetEvent isBreakOnTag = null)
        : base(name, threadSafe, null, isBreakOnError, isBreakOnTag)
    {
        AllowedActivityTags.TryAdd(nameof(ReceiverErrorKey), ReceiverErrorKey);
        AllowedActivityTags.TryAdd(nameof(RecorderErrorKey), RecorderErrorKey);
        AllowedActivityTags.TryAdd(nameof(ReceiverErrorDisconnectedKey), ReceiverErrorDisconnectedKey);
        AllowedActivityTags.TryAdd(nameof(ReceiverFatalErrorKey), ReceiverFatalErrorKey);
        AllowedActivityTags.TryAdd(nameof(RecorderFatalErrorKey), RecorderFatalErrorKey);
        AllowedActivityTags.TryAdd(nameof(ReceiverStoppedTryRestartKey), ReceiverStoppedTryRestartKey);
        AllowedActivityTags.TryAdd(nameof(ImportDeviceSecurityKeysKey), ImportDeviceSecurityKeysKey);
        AllowedActivityTags.TryAdd(nameof(StartReceivingKey), StartReceivingKey);
        AllowedActivityTags.TryAdd(nameof(StopReceivingKey), StopReceivingKey);
        AllowedActivityTags.TryAdd(nameof(WalkByReceiverONKey), WalkByReceiverONKey);
        AllowedActivityTags.TryAdd(nameof(ItemReceivedKey), ItemReceivedKey);
        AllowedActivityTags.TryAdd(nameof(CheckingQueueKey), CheckingQueueKey);
        AllowedActivityTags.TryAdd(nameof(WritingItemDequeuedKey), WritingItemDequeuedKey);
        AllowedActivityTags.TryAdd(nameof(StoringDequeuedKey), StoringDequeuedKey);
        AllowedActivityTags.TryAdd(nameof(ReadingFromChannelKey), ReadingFromChannelKey);
        AllowedActivityTags.TryAdd(nameof(SkipRecordingKey), SkipRecordingKey);
        AllowedActivityTags.TryAdd(nameof(ProcessIncomingDataKey), ProcessIncomingDataKey);
        AllowedActivityTags.TryAdd(nameof(UnableToDecryptKey), UnableToDecryptKey);
        AllowedActivityTags.TryAdd(nameof(EnqueueforStoringKey), EnqueueforStoringKey);
    }

    protected override void TraceCore(TrnTraceParameters parameters)
    {
        Debug.WriteLine($"{parameters.FormatOrMessage}, {parameters.Args.ValueToString()}");
        base.TraceCore(parameters);
    }
}
#endif