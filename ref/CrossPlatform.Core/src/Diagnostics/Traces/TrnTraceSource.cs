using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions;


namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class TrnTraceSource : ITrnTraceSource
    {
        public TrnTraceSource(string name)
            : this(name, SourceLevels.Off)
        {
        }

        public TrnTraceSource(string name, SourceLevels defaultLevel)
        {
            var sourceSwitch = new TrnSourceSwitch(name);
            sourceSwitch.Level = defaultLevel;

            Initialize(name, sourceSwitch);
        }

        public TrnTraceSource(string name, TrnSourceSwitch sourceSwitch)
        {
            Initialize(name, sourceSwitch);
        }

        protected virtual void Initialize(string name, TrnSourceSwitch sourceSwitch)
        {
            InnerTraceSource = new TraceSource(name)
            {
                Switch = sourceSwitch
            };
        }

        protected TraceSource InnerTraceSource { get; private set; }

        public string Name => InnerTraceSource.Name;

        public TraceListenerCollection Listeners => InnerTraceSource.Listeners;

        public SourceSwitch Switch => InnerTraceSource.Switch;

        public virtual void TraceData(TraceEventType eventType, int id, object data)
        {
            InnerTraceSource.TraceData(eventType, id, data);
        }

        public virtual void TraceData(TraceEventType eventType, int id, params object[] data)
        {
            InnerTraceSource.TraceData((TraceEventType)eventType, id, data);
        }

        public virtual void TraceEvent(TraceEventType eventType, int id)
        {
            InnerTraceSource.TraceEvent(eventType, id);
        }

        public virtual void TraceEvent(TraceEventType eventType, int id, string message)
        {
            InnerTraceSource.TraceEvent(eventType, id, message);
        }

        public virtual void TraceEvent(TraceEventType eventType, int id, string format, params object[] args)
        {
            InnerTraceSource.TraceEvent(eventType, id, format, args);
        }

        public virtual void TraceInformation(string message)
        {
            InnerTraceSource.TraceInformation(message);
        }

        public virtual void TraceInformation(string format, params object[] args)
        {
            InnerTraceSource.TraceInformation(format, args);
        }

        public virtual void TraceTransfer(int id, string message, Guid relatedActivityId)
        {
            InnerTraceSource.TraceTransfer(id, message, relatedActivityId);
        }

        public void Flush() { InnerTraceSource.Flush(); }

        public void Close() { InnerTraceSource.Close(); }

        public override string ToString()
        {
            return new TrnStringBuilder(Name)
                        .AddIf(Switch is not null, () => $"{Switch.Level}");
        }
    }

    //public class TrnTraceSource<TSwitch, TEventType> : TrnTraceSource
    //    where TSwitch : TrnSourceSwitch
    //    where TEventType : struct, IConvertible
    //{
    //    public TrnTraceSource(string name)
    //        : base(name)
    //    {
    //        Type switchType = typeof(TSwitch);

    //        var constructorInfo = switchType.GetConstructor(new Type[] { typeof(string) });

    //        Switch = (TSwitch)constructorInfo.Invoke(new object[] { name });
    //    }

    //    public new TSwitch Switch
    //    {
    //        get { return (TSwitch)InnerTraceSource.Switch; }
    //        set { InnerTraceSource.Switch = value; }
    //    }

    //    public void TraceEvent(TEventType eventType, int id, string format, params object[] args)
    //    {
    //        int eventTypeValue = Convert.ToInt32(eventType, CultureInfo.InvariantCulture);
    //        InnerTraceSource.TraceEvent((TraceEventType)eventTypeValue, id, format, args);
    //    }

    //    public void TraceEvent(TEventType eventType, int id, string format)
    //    {
    //        int eventTypeValue = Convert.ToInt32(eventType, CultureInfo.InvariantCulture);
    //        InnerTraceSource.TraceEvent((TraceEventType)eventTypeValue, id, format);
    //    }
    //}
}