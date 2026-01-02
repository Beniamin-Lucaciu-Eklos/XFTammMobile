using System;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    public interface IMdmTracesInternalCommunications
    {
        void Enqueue(InternalCommunicationsTraceBufferedV1 dto);

        bool CanEnqueue(InternalCommunicationsTraceBufferedV1 dto);

        InternalCommunicationsTraceBufferedV1 TryDequeue();

        void Clear();

        int Count { get; }
    }

    [ExcludeFromCodeCoverage]
    public class MdmTracesInternalCommunications : IMdmTracesInternalCommunications
    {
        protected readonly object _lock = new object();

        private readonly ITrnLogger _logger;

        private ConcurrentQueue<InternalCommunicationsTraceBufferedV1> _queue;

        public MdmTracesInternalCommunications(MdmTracesInternalCommunicationsSettings settings, ITrnLogger logger)
        {
            Settings = TrnGuard.ThrowIfNull(settings, nameof(settings));
            _logger = logger;
            _queue = new ConcurrentQueue<InternalCommunicationsTraceBufferedV1>();
        }

        protected MdmTracesInternalCommunicationsSettings Settings { get; }

        public int Count => _queue.Count;

        public void Enqueue(InternalCommunicationsTraceBufferedV1 dto)
        {
            lock (_lock)
            {
                if (_queue.Count < Settings.MaxBufferSize)
                    _queue.Enqueue(dto);
                else
                    _logger.WriteWarning($"CommunicationsTraceLoggedV1Service.Enqueue: could not store element in local buffer because buffer size ({Settings.MaxBufferSize}) has been reached! Element to be added:{Environment.NewLine}{dto}");
            }
        }

        public bool CanEnqueue(InternalCommunicationsTraceBufferedV1 dto)
        {
            Func<bool> inapplicableQueue = () =>
            {
                if (dto.Technology == MdmCommunicationsTraceTechnology.Queue && dto.CommunicationType != null)
                {
                    return !Settings.CommunicationTypeForQueueTechnologySettings.Contains(dto.CommunicationType.Value);
                }
                return false;
            };

            var canEnqueue = Settings.ExternalSystemSettings.Contains(dto.ExternalSystem)
                                && Settings.TechnologySettings.Contains(dto.Technology)
                                && !inapplicableQueue()
                                && Settings.DirectionSettings.Contains(dto.Direction)
                                && Settings.CommunicationStatusSettings.Contains(dto.CommunicationStatus)
                                && Settings.ContentTypeSettings.Contains(dto.ContentType);

            return canEnqueue;
        }

        public InternalCommunicationsTraceBufferedV1 TryDequeue()
        {
            InternalCommunicationsTraceBufferedV1 result = null;
            _queue.TryDequeue(out result);
            return result;
        }

        public void Clear()
        {
            lock (_lock)
            {
                _queue = new ConcurrentQueue<InternalCommunicationsTraceBufferedV1>();
            }
        }
    }
}
