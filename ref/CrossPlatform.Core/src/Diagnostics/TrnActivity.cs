using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using TelemData = System.Collections.Generic.KeyValuePair<string, object>;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    public interface ITrnActivity : IDisposable
    {
        ActivityTraceFlags ActivityTraceFlags { get; set; }
        IEnumerable<KeyValuePair<string, string>> Baggage { get; }
        ActivityContext Context { get; }
        string DisplayName { get; set; }
        TimeSpan Duration { get; }
        string Id { get; }
        ActivityIdFormat IdFormat { get; }
        bool IsAllDataRequested { get; set; }
        ActivityKind Kind { get; }
        IEnumerable<ActivityLink> Links { get; }
        string OperationName { get; }
        Activity Parent { get; }
        string ParentId { get; }
        ActivitySpanId ParentSpanId { get; }
        bool Recorded { get; }
        string RootId { get; }
        ActivitySource Source { get; }
        ActivitySpanId SpanId { get; }
        DateTime StartTimeUtc { get; }
        IEnumerable<TelemData> TagObjects { get; }
        IEnumerable<KeyValuePair<string, string>> Tags { get; }
        ActivityTraceId TraceId { get; }
        string TraceStateString { get; }

        TrnActivity AddBaggage(string key, string value);
        TrnActivity AddTag(string key, object value);
        TrnActivity AddTag(string key, string value);
        string GetBaggageItem(string key);
        TrnActivity SetEndTime(DateTime endTimeUtc);
        TrnActivity SetParentId(ActivityTraceId traceId, ActivitySpanId spanId, ActivityTraceFlags activityTraceFlags = ActivityTraceFlags.None);
        TrnActivity SetParentId(string parentId);
        TrnActivity SetStartTime(DateTime startTimeUtc);
        TrnActivity SetTag(string key, object value);
        TrnActivity Start();
        void Stop();

        ITrnLogger Logger { get; }
    }

    /// <summary>
    /// Represents an operation with context to be used for logging.
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class TrnActivity : ITrnActivity
    {
        protected Activity UnderlyingActivity { get; private set; }

        private readonly ManualResetEvent _mreStarted = new ManualResetEvent(false);
        private readonly ManualResetEvent _mreStopped = new ManualResetEvent(false);

        internal protected TrnActivity(string operationName, ITrnLogger logger)
        {
            UnderlyingActivity = new Activity(operationName);
            Logger = logger;
        }

        internal protected TrnActivity(Activity underlyingActivity, ITrnLogger logger)
        {
            UnderlyingActivity = underlyingActivity;
            Logger = logger;
        }

        public static TrnActivity FromCurrentOrNull(ITrnLogger logger)
        {
            Activity activity = Activity.Current;
            return activity is not null ? new TrnActivity(activity, logger) : null;
        }

        /// <summary>
        /// Gets the relationship between the activity, its parents, and its children in a trace.
        /// </summary>
        /// <returns>One of the enumeration values that indicate relationship between the activity,
        /// its parents, and its children in a trace</returns>
        public virtual ActivityKind Kind => UnderlyingActivity.Kind;

        /// <summary>
        /// Gets the operation name
        /// </summary>
        /// <returns>The name of the operation</returns>
        public virtual string OperationName => UnderlyingActivity.OperationName;

        /// <summary>
        /// Gets or sets the display name of the activity.
        /// </summary>
        ///<returns>A string that represents the activity display name</returns>
        public virtual string DisplayName
        {
            get => UnderlyingActivity.DisplayName;
            set => UnderlyingActivity.DisplayName = value;
        }

        /// <summary>
        /// Get the activity source associated with this activity.
        /// </summary>
        public virtual ActivitySource Source => UnderlyingActivity.Source;

        //
        // Summary:
        //     Gets the parent System.Diagnostics.Activity that created this activity.
        //
        // Returns:
        //     The parent of this System.Diagnostics.Activity, if it is from the same process,
        //     or null if this instance has no parent (it is a root activity) or if the parent
        //     is from outside the process.
        public virtual Activity Parent => UnderlyingActivity.Parent;

        //
        // Summary:
        //     Gets the duration of the operation.
        //
        // Returns:
        //     The delta between System.Diagnostics.Activity.StartTimeUtc and the end time if
        //     the System.Diagnostics.Activity has ended (System.Diagnostics.Activity.Stop or
        //     System.Diagnostics.Activity.SetEndTime(System.DateTime) was called), or System.TimeSpan.Zero
        //     if the System.Diagnostics.Activity has not ended and System.Diagnostics.Activity.SetEndTime(System.DateTime)
        //     was not called.
        public virtual TimeSpan Duration => UnderlyingActivity.Duration;

        //
        // Summary:
        //     Gets the time when the operation started.
        //
        // Returns:
        //     The UTC time that the operation started.
        public virtual DateTime StartTimeUtc => UnderlyingActivity.StartTimeUtc;

        //
        // Summary:
        //     Gets an identifier that is specific to a particular request.
        //
        // Returns:
        //     The activity ID.
        public virtual string Id => UnderlyingActivity.Id;

        //
        // Summary:
        //     Gets the ID of this activity's parent.
        //
        // Returns:
        //     The parent ID, if one exists, or null if it does not.
        public virtual string ParentId => UnderlyingActivity.ParentId;

        //
        // Summary:
        //     Gets the root ID of this System.Diagnostics.Activity.
        //
        // Returns:
        //     The root ID, or null if the current instance has either a System.Diagnostics.Activity.ParentId
        //     or an System.Diagnostics.Activity.Id.
        public virtual string RootId => UnderlyingActivity.RootId;

        //
        // Summary:
        //     Gets a collection of key/value pairs that represent information that will be
        //     logged along with the System.Diagnostics.Activity to the logging system.
        //
        // Returns:
        //     An enumeration of string-string key-value-pairs.
        public virtual IEnumerable<KeyValuePair<string, string>> Tags => UnderlyingActivity.Tags;

        //
        // Summary:
        //     Returns the list of tags representing information to log along with the activity.
        //     This information is not passed on to the children of this activity.
        //
        // Returns:
        //     A key-value pair enumeration of tags and objects.
        public virtual IEnumerable<TelemData> TagObjects => UnderlyingActivity.TagObjects;

        //
        // Summary:
        //     Gets the list of all the activity links attached to this activity.
        //
        // Returns:
        //     An enumeration of activity links attached to this activity. If the activity has
        //     no links, returns an empty enumeration.
        public virtual IEnumerable<ActivityLink> Links => UnderlyingActivity.Links;

        //
        // Summary:
        //     Gets a collection of key/value pairs that represents information that is passed
        //     to children of this System.Diagnostics.Activity.
        //
        // Returns:
        //     An enumeration of string-string key-value pairs.
        public virtual IEnumerable<KeyValuePair<string, string>> Baggage => UnderlyingActivity.Baggage;

        //
        // Summary:
        //     Gets the context of the activity. Context becomes valid only if the activity
        //     has been started.
        //
        // Returns:
        //     The context of the activity, if the activity has been started; otherwise, returns
        //     the default context.
        public virtual ActivityContext Context => UnderlyingActivity.Context;

        //
        // Summary:
        //     Gets the W3C tracestate header.
        //
        // Returns:
        //     The W3C tracestate header.
        public virtual string TraceStateString => UnderlyingActivity.TraceStateString;

        //
        // Summary:
        //     Gets the SPAN part of the System.Diagnostics.Activity.Id.
        //
        // Returns:
        //     The ID for the SPAN part of System.Diagnostics.Activity.Id, if the System.Diagnostics.Activity
        //     has the W3C format; otherwise, a zero SpanId.
        public virtual ActivitySpanId SpanId => UnderlyingActivity.SpanId;

        //
        // Summary:
        //     Gets the TraceId part of the System.Diagnostics.Activity.Id.
        //
        // Returns:
        //     The ID for the TraceId part of the System.Diagnostics.Activity.Id, if the ID
        //     has the W3C format; otherwise, a zero TraceId.
        public virtual ActivityTraceId TraceId => UnderlyingActivity.TraceId;

        //
        // Summary:
        //     Gets a value that indicates whether the W3CIdFlags.Recorded flag is set.
        //
        // Returns:
        //     true if the W3CIdFlags.Recorded flag is set; otherwise, false.
        public virtual bool Recorded => UnderlyingActivity.Recorded;

        //
        // Summary:
        //     Indicates if the this activity should be populated with all the propagation information,
        //     as well as all the other properties such as links, tags and events.
        //
        // Returns:
        //     true if the activity should be populated; false otherwise.
        public virtual bool IsAllDataRequested
        {
            get => UnderlyingActivity.IsAllDataRequested;
            set => UnderlyingActivity.IsAllDataRequested = value;
        }

        //
        // Summary:
        //     Gets the flags (defined by the W3C ID specification) associated with the activity.
        //
        // Returns:
        //     the flags associated with the activity.
        public virtual ActivityTraceFlags ActivityTraceFlags
        {
            get => UnderlyingActivity.ActivityTraceFlags;
            set => UnderlyingActivity.ActivityTraceFlags = value;
        }

        //
        // Summary:
        //     Gets the parent's System.Diagnostics.Activity.SpanId.
        //
        // Returns:
        //     The parent's System.Diagnostics.Activity.SpanId.
        public virtual ActivitySpanId ParentSpanId => UnderlyingActivity.ParentSpanId;

        //
        // Summary:
        //     Gets the format for the System.Diagnostics.Activity.Id.
        //
        // Returns:
        //     The format for the System.Diagnostics.Activity.Id.
        public virtual ActivityIdFormat IdFormat => UnderlyingActivity.IdFormat;

        //
        // Summary:
        //     Returns the value of a key-value pair added to the activity with System.Diagnostics.Activity.AddBaggage(System.String,System.String).
        //
        // Parameters:
        //   key:
        //     The baggage key.
        //
        // Returns:
        //     The value of the key-value-pair item if it exists, or null if it does not exist.
        public virtual string GetBaggageItem(string key)
        {
            return UnderlyingActivity.GetBaggageItem(key);
        }

        //
        // Summary:
        //     Updates the System.Diagnostics.Activity to have a new tag with the provided key
        //     and value.
        //
        // Parameters:
        //   key:
        //     The tag key.
        //
        //   value:
        //     The tag value.
        //
        // Returns:
        //     this for convenient chaining.
        public virtual TrnActivity AddTag(string key, string value)
        {
            UnderlyingActivity.AddTag(key, value);
            return this;
        }

        //
        // Summary:
        //     Updates the activity to have a tag with an additional key and value.
        //
        // Parameters:
        //   key:
        //     The tag key name.
        //
        //   value:
        //     The tag value mapped to the input key.
        //
        // Returns:
        //     this for convenient chaining.
        public virtual TrnActivity AddTag(string key, object value)
        {
            UnderlyingActivity.AddTag(key, value);
            return this;
        }

        //
        // Summary:
        //     Adds or update the activity tag with the input key and value.
        //
        // Parameters:
        //   key:
        //     The tag key name.
        //
        //   value:
        //     The tag value mapped to the input key.
        //
        // Returns:
        //     this for convenient chaining.
        public virtual TrnActivity SetTag(string key, object value)
        {
            UnderlyingActivity.SetTag(key, value);
            return this;
        }

        //
        // Summary:
        //     Updates the System.Diagnostics.Activity to have a new baggage item with the specified
        //     key and value.
        //
        // Parameters:
        //   key:
        //     The baggage key.
        //
        //   value:
        //     The baggage value.
        //
        // Returns:
        //     this for convenient chaining.
        public virtual TrnActivity AddBaggage(string key, string value)
        {
            UnderlyingActivity.AddBaggage(key, value);
            return this;
        }

        //
        // Summary:
        //     Updates this System.Diagnostics.Activity to indicate that the System.Diagnostics.Activity
        //     with an ID of parentId caused this System.Diagnostics.Activity.
        //
        // Parameters:
        //   parentId:
        //     The ID of the parent operation.
        //
        // Returns:
        //     this for convenient chaining.
        public virtual TrnActivity SetParentId(string parentId)
        {
            UnderlyingActivity.SetParentId(parentId);
            return this;
        }

        //
        // Summary:
        //     Sets the parent ID using the W3C convention of a TraceId and a SpanId.
        //
        // Parameters:
        //   traceId:
        //     The parent activity's TraceId.
        //
        //   spanId:
        //     The parent activity's SpanId.
        //
        //   activityTraceFlags:
        //     One of the enumeration values that specifies flags defined by the W3C standard
        //     that are associated with an activity.
        //
        // Returns:
        //     this for convenient chaining.
        public virtual TrnActivity SetParentId(ActivityTraceId traceId, ActivitySpanId spanId, ActivityTraceFlags activityTraceFlags = ActivityTraceFlags.None)
        {
            UnderlyingActivity.SetParentId(traceId, spanId, activityTraceFlags);
            return this;
        }

        //
        // Summary:
        //     Sets the start time of this System.Diagnostics.Activity.
        //
        // Parameters:
        //   startTimeUtc:
        //     The System.Diagnostics.Activity start time in UTC.
        //
        // Returns:
        //     this for convenient chaining.
        public virtual TrnActivity SetStartTime(DateTime startTimeUtc)
        {
            UnderlyingActivity.SetStartTime(startTimeUtc);
            return this;
        }

        //
        // Summary:
        //     Updates the System.Diagnostics.Activity to set its System.Diagnostics.Activity.Duration
        //     as the difference between System.Diagnostics.Activity.StartTimeUtc and the specified
        //     stop time.
        //
        // Parameters:
        //   endTimeUtc:
        //     The UTC stop time.
        //
        // Returns:
        //     this for convenient chaining.
        public virtual TrnActivity SetEndTime(DateTime endTimeUtc)
        {
            UnderlyingActivity.SetEndTime(endTimeUtc);
            return this;
        }

        //
        // Summary:
        //     Starts the activity.
        //
        // Returns:
        //     this for convenient chaining.
        public virtual TrnActivity Start()
        {
            UnderlyingActivity.Start();
            _mreStarted.Set();
            _mreStopped.Reset();
            return this;
        }

        //
        // Summary:
        //     Stops the activity.
        public virtual void Stop()
        {
            UnderlyingActivity.Stop();
            _mreStopped.Set();
        }

        public virtual ITrnLogger Logger { get; }

        public virtual void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                try
                {
                    if (_mreStopped.WaitOne(0))
                        Stop();
                }
                catch
                {
                    //nothing to do here
                }

                UnderlyingActivity?.Dispose();
                UnderlyingActivity = null;
            }
        }
    }
}
