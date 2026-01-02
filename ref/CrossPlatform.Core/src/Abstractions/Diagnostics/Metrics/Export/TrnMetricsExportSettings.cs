using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class TrnMetricsExportSettings
    {
        /// <summary>
        /// Gets or sets the target to which the exporter is going to send telemetry.
        /// Must be a valid Uri with scheme (http or https) and host, and
        /// may contain a port and path.
        /// </summary>
        public Uri Endpoint { get; set; }

        /// <summary>
        /// Gets or sets optional headers for the connection. Refer to the <a href="https://github.com/open-telemetry/opentelemetry-specification/blob/main/specification/protocol/exporter.md#specifying-headers-via-environment-variables">
        /// specification</a> for information on the expected format for Headers.
        /// </summary>
        public string Headers { get; set; }

        /// <summary>
        /// Gets or sets the the OTLP transport protocol. Supported values: Grpc and HttpProtobuf.
        /// The default value is <see cref="TrnMetricsExtensions.DefaultExportProtocol">
        /// </summary>
        public TrnMetricsProtocol Protocol { get; set; }

        /// <summary>
        /// Gets or sets the max waiting time (in milliseconds) for the backend to process each batch. The default value is <see cref="TrnMetricsExtensions.DefaultExportTimeoutMilliseconds>"/>.
        /// </summary>
        public int TimeoutMilliseconds { get; set; }

        /// <summary>
        /// Gets or sets the max export interval (in milliseconds). The default value is <see cref="TrnMetricsExtensions.DefaultExportIntervalMilliseconds>"/>.
        /// </summary>
        public int PeriodMilliseconds { get; set; }
    }
}
