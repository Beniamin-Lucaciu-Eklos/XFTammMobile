using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;
using Terranova.EIP.Plugin.MDM.App;
using Terranova.WebApi.VirtualServices;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.VirtualServices.SwMassiveOperation
{
    [VirtualService(VirtualServicesKeys.SwMassiveOperationVirtualServiceConfiguration.ServiceName, typeof(GlobalResources.VirtualServices))]
    public class SwMassiveOperationVirtualService : TrnEIPVirtualService<SwMassiveOperationVirtualServiceUnitOfWork>
    {
        private Task _thWork1;
        private Task _thWork2;
        private SwMassiveOperationVirtualServiceUnitOfWork _unitWork1;
        private SwMassiveOperationVirtualServiceUnitOfWork _unitWork2;
        public CancellationTokenSource CancellationTokenSource { get; private set; }

        public SwMassiveOperationVirtualService(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
             : base(VirtualServiceLogTags.SwMassiveOperation, provider, logger)
        {
            CancellationTokenSource = new CancellationTokenSource();
        }

        protected override SwMassiveOperationVirtualServiceUnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return new SwMassiveOperationVirtualServiceUnitOfWork(context);
        }

        private IMdmContext BuildContext()
        {
            var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);
            return context;
        }

        protected virtual TConfiguration GetVirtualServiceConfiguration<TConfiguration>()
        {
            var configuration = UnitOfWork.Framework.GetVirtualServiceConfigurationByHostIdOrDefault<TConfiguration>(SwMassiveOperationVirtualServiceConfiguration.ServiceName, UnitOfWork.Context.Settings.HostId);

            IHealthVirtualService _Health = new HealthVirtualServiceSingleton();
            var health = _Health[$"{VirtualServicesKeys.SwMassiveOperationVirtualServiceConfiguration.ServiceName}"];
            health.SetBaseInfo(VirtualServicesKeys.SwMassiveOperationVirtualServiceConfiguration.ServiceName, UnitOfWork.Context.Settings.HostId, MdmConstants.AllTasksName);
            health.Configuration = configuration.SerializeAsJson(UnitOfWork.Context);
            health.SetStatus(HealthItemVirtualService.HealthItemStatus.Running);

            return configuration;
        }

        protected override void OnStart()
        {
            Logger.WriteDebug("Starting", Tag);
            try
            {
                var configuration = this.GetVirtualServiceConfiguration<SwMassiveOperationVirtualServiceConfiguration>();
                if (configuration == null) return; //Cannot null, only for sonarqube

                if (configuration.ManagePendingRequests == null || configuration.ManagePendingRequests.Enabled)
                {
                    _unitWork1 = BuildUnitOfWork();
                    _unitWork1.SetConfiguration(configuration);
                    _thWork1 = Task.Factory.StartNew(() => _unitWork1.ManagePendingRequestsAsync(CancellationTokenSource.Token), TaskCreationOptions.LongRunning);
                }
                else
                {
                    UnitOfWork.Logger.WriteInfo($"{nameof(configuration.ManagePendingRequests)} in Massive Operation Virtual Service({SwMassiveOperationVirtualServiceConfiguration.ServiceName}) disabled ");
                }
                if (configuration.ProcessDataRequests == null || configuration.ProcessDataRequests.Enabled)
                {
                    _unitWork2 = BuildUnitOfWork();
                    _unitWork2.SetConfiguration(configuration);
                    _thWork2 = Task.Factory.StartNew(() => _unitWork2.ProcessDataRequestsAsync(CancellationTokenSource.Token), TaskCreationOptions.LongRunning);
                }
                else
                {
                    UnitOfWork.Logger.WriteInfo($"{nameof(configuration.ProcessDataRequests)} in Massive Operation Virtual Service({SwMassiveOperationVirtualServiceConfiguration.ServiceName}) disabled ");
                }
                Logger.WriteDebug("Started", Tag);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }

        protected override void OnStop()
        {
            Logger.WriteDebug("Stopping", Tag);
            try
            {
                Logger.WriteInfo($"Stop Requested");

                CancellationTokenSource.Cancel();

                List<Task> TaskList = new List<Task>();
                if (_thWork1 != null)
                {
                    TaskList.Add(_thWork1);
                }

                if (_thWork2 != null)
                {
                    TaskList.Add(_thWork2);
                }

                Task.WaitAll(TaskList.ToArray());

                IHealthVirtualService _Health = new HealthVirtualServiceSingleton();
                var health = _Health[$"{VirtualServicesKeys.SwMassiveOperationVirtualServiceConfiguration.ServiceName}"];
                health.SetStatus(HealthItemVirtualService.HealthItemStatus.Stopped);

                Logger.WriteDebug("Stopped", Tag);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, Tag);
            }
            finally
            {
                try
                {
                    _unitWork1?.Dispose();
                }
                catch (Exception exDisposing)
                {
                    Logger.WriteError(exDisposing, Tag);
                }

                try
                {
                    _unitWork2?.Dispose();
                }
                catch (Exception exDisposing)
                {
                    Logger.WriteError(exDisposing, Tag);
                }
            }
        }
    }
}