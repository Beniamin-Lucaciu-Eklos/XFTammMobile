using Moq;
using Moq.Protected;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualServices;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Entities;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;
using static Terranova.EIP.Plugin.MDM.Tests.VirtualServices.VirtualServiceRunnerTester;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks
{
    public static partial class MockUtils
    {
        public static Mock<T> CreateVirtualServiceMock<T, Tconfiguration>(IMdmUnitOfWork uow, Tconfiguration configuration, CancellationToken? cancellationToken) where T : class, IMdmVirtualService<Tconfiguration> where Tconfiguration : IVirtualServiceConfiguration
        {
            var mock = CreateVirtualServiceMock<T, Tconfiguration>(uow, cancellationToken);
            mock.Protected().Setup<IVirtualServiceConfiguration>("GetVirtualServiceConfiguration").Returns(configuration);
            return mock;
        }

        public static Mock<T> CreateVirtualServiceMock<T, Tconfiguration>(IMdmUnitOfWork uow, CancellationToken? cancellationToken) where T : class, IMdmVirtualService<Tconfiguration>
        {
            if (!cancellationToken.HasValue)
            {
                cancellationToken = CancellationToken.None;
            }
            var mock = new Mock<T>(new Model.Common.ECDataProvider(), new TUFramework.Logging.LoggerManager()) { CallBase = true };

            mock.Setup(x => x.Close()).Callback(() =>
            {
            }).Verifiable(); ;

            mock.Protected().Setup<IVirtualServiceLongRunningTask>("BuildVirtualServiceLongRunningTask", ItExpr.IsAny<int>()).Returns((int delay) => new VirtualServiceLongRunningTaskMock(delay, cancellationToken.Value));
            mock.Protected().Setup<IMdmContext>("BuildContext").Returns(() => { throw new Exception("There are UnitOfWork not Mocked"); });
            mock.Protected().Setup<IMdmUnitOfWork>("BuildUnitOfWork").Returns(uow);
            return mock;
        }

        public static Mock<T> CreateVirtualServiceMockOnlyForRunTestTask<T, Tconfiguration>(IMdmUnitOfWork uow, CancellationTokenSource cancellationToken, ConcurrentDictionary<string, CheckVirtualServiceRun> taskOperations) where T : class, IMdmVirtualService<Tconfiguration> where Tconfiguration : IVirtualServiceConfiguration
        {
            IHealthVirtualService health = new HealthVirtualServiceSingleton();
            if (cancellationToken.Token == CancellationToken.None)
            {
                throw new Exception("Token cannot be CancellationToken.None. Use valid token");
            }
            var mock = new Mock<T>(new Model.Common.ECDataProvider(), new TUFramework.Logging.LoggerManager()) { CallBase = true };

            mock.Protected().Setup<IVirtualServiceLongRunningTask>("BuildVirtualServiceLongRunningTask", ItExpr.IsAny<int>()).Returns((int delay) => new VirtualServiceLongRunningTaskForRunTestTask(delay, cancellationToken.Token, health, taskOperations));
            mock.Protected().Setup<IMdmContext>("BuildContext").Returns(() => { throw new Exception("There are UnitOfWork not Mocked"); });
            mock.Protected().Setup<IMdmUnitOfWork>("BuildUnitOfWork").Returns(uow);
            mock.Protected().SetupGet<CancellationTokenSource>("CancellationTokenSource").Returns(cancellationToken);
            return mock;
        }
    }
}
