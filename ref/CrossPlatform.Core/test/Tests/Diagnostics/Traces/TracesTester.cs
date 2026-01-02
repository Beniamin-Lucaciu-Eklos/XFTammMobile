using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Threading.Tasks;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests.Diagnostics.OpenTelemetry
{
    public class TracesTester
    {
        [Fact]
        public void TestTraces()
        {
            var source1 = new ActivitySource($"M.1");
            var testSampler = new AlwaysOnSampler();
            var tracerProvider = Sdk.CreateTracerProviderBuilder()
                            .AddSource(source1.Name)
                            .SetSampler(testSampler)
                            .AddProcessor(new SampleProcessor())
                            .AddConsoleExporter()
                            .Build();

            using (var rootActivity = source1.StartActivity("root"))
            {
                //new RandomTester().UniqueRandomNumbers();

                new ExtensionsTester().CanConvertIsoCodeToTrnLanguage("en-US", Abstractions.TrnLanguage.EN);
                //new LoggerTester().TestTags();
                //new UnitOfWorkTester().TestConnnectionRecover(1000, 5000);
                //new ExtensionsTester().TestXmlGetElementsByNamespace((XmlExtensionsTesterDataItem)new XmlExtensionsTesterData().First()[0]);
                //new TapTester().TestTaskTimeout();
                //new JsonSerializationTester().TestConvertJsonStringToCamelCaseStringByExpando();
                //new Serialization.JsonSerializationTester().TestTimeSpanJsonDeserialize();
                //new IocTester().Test();
                //SampleEntity sampleEntity = new SampleEntity();

                //var a = sampleEntity.GetPropertyNameAndValue(x => x.Name);

                //rootActivity?.SetTag("foo", 1);
                //rootActivity?.SetTag("bar", "Hello, World!");
                //rootActivity?.SetTag("baz", new int[] { 1, 2, 3 });
                //rootActivity?.SetStatus(ActivityStatusCode.Ok);

            }
        }

    }
}
