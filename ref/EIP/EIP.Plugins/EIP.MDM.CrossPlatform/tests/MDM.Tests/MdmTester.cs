using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public abstract partial class MdmTester
    {
        private bool _withDatabaseSupport;

        protected MdmTester(bool withDatabaseSupport)
        {
            _withDatabaseSupport = withDatabaseSupport;

            MdmAppRegisterStub.Ensure();

            if (withDatabaseSupport)
                MdmContextFactoryStub.EnsureAuthenticatedUser();
        }

        protected static IMdmContext CreateNonDbContext(ITrnLogger logger)
        {
            var context = MdmApplicationStub.Current.ContextFactory.CreateNonDbContext(logger);
            return context;
        }

        protected static IMdmContext CreateNonDbContext(ITrnTextEncryptor encryptor, ITrnLogger logger)
        {
            var context = MdmApplicationStub.Current.ContextFactory.CreateNonDbContext(encryptor, logger);
            return context;
        }

        protected static IMdmContext CreateDbContext(ITrnLogger logger)
        {
            var context = MdmApplicationStub.Current.ContextFactory.Create(logger);
            return context;
        }

        protected IMdmContext TestContext => _withDatabaseSupport
                                                ? CreateDbContext(new TrnLoggerStub())
                                                : CreateNonDbContext(new TrnLoggerStub());

        public static IEnumerable<object[]> GetCancellationTokenNone()
        {
            yield return new object[] { CancellationToken.None };
        }

        public static IEnumerable<object[]> GetOnConsoleLogMessage()
        {
            yield return new object[] { new OnLogMessage(message => Debug.WriteLine(message)) };
        }
    }

    public abstract class MdmParallelTester : MdmTester
    {
        protected MdmParallelTester()
            : base(false)
        {
        }
    }

    public abstract class MdmNonParallelTester : MdmTester
    {
        protected const string NonParallelCollection = "NonParallelCollection";

        protected MdmNonParallelTester()
            : base(true)
        {
        }
    }
}