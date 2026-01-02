using OpenTelemetry;
using System;
using System.Diagnostics;

namespace Terranova.CrossPlatform.Core.Tests.Diagnostics.OpenTelemetry
{
    public class SampleProcessor : BaseProcessor<Activity>
    {
        public SampleProcessor(string name = nameof(SampleProcessor))
        {
            Name = name;
        }

        public override void OnStart(Activity activity)
        {
            Console.WriteLine($"{Name}.OnStart({activity.DisplayName})");
        }

        public override void OnEnd(Activity activity)
        {
            Console.WriteLine($"{Name}.OnEnd({activity.DisplayName})");
        }

        protected override bool OnForceFlush(int timeoutMilliseconds)
        {
            Console.WriteLine($"{Name}.OnForceFlush({timeoutMilliseconds})");
            return true;
        }

        protected override bool OnShutdown(int timeoutMilliseconds)
        {
            Console.WriteLine($"{Name}.OnShutdown({timeoutMilliseconds})");
            return true;
        }

        protected override void Dispose(bool disposing)
        {
            Console.WriteLine($"{Name}.Dispose({disposing})");
        }

        public string Name { get; }
    }
}
