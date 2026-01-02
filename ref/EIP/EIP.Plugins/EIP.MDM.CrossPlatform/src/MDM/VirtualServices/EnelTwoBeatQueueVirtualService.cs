using System;
using System.Collections.Concurrent;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.App;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.EnelTwoBeat;
using Terranova.WebApi.VirtualServices;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    //TODO [CR][TWOBEAT AXE]
    public abstract class EnelTwoBeatQueueVirtualService : TrnEIPVirtualService<EnelTwoBeatQueuesV1UnitOfWork>
    {
        public EnelTwoBeatQueueVirtualService(string tag, ConcurrentQueue<QueueCommandV1> sendQueue,
                                                Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(tag, provider, logger)
        {
            Logger.WriteDebug("Instantiate", Tag);
            try
            {
                SendQueue = sendQueue;
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }

        protected override void OnStart()
        {
            Logger.WriteDebug("Starting", Tag);
            try
            {
                StartQueues();
                Logger.WriteDebug("Started", Tag);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }

        protected abstract void StartQueues();

        protected override void OnStop()
        {
            Logger.WriteDebug("Stopping", Tag);
            try
            {
                UnitOfWork.StopAll();

                Logger.WriteDebug("Stopped", Tag);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, Tag);
            }
        }

        public ConcurrentQueue<QueueCommandV1> SendQueue { get; }

        protected override EnelTwoBeatQueuesV1UnitOfWork BuildUnitOfWork()
        {
            var context = BuildContext();
            return new EnelTwoBeatQueuesV1UnitOfWork(context, SendQueue);
        }

        private IMdmContext BuildContext()
        {
            var context = MdmApplication.Current.ContextFactory.Create(Model.Common.EIPEnvironment.IDNs[0]);
            return context;
        }
    }
}