using System;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.App;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public class MdmTracesFactoryStub : MdmTracesFactory
    {
        private static readonly Lazy<MdmTracesFactoryStub> _instance = new Lazy<MdmTracesFactoryStub>(() => new MdmTracesFactoryStub());
        public static new MdmTracesFactoryStub Instance => _instance.Value;

        private MdmTracesFactoryStub()
        {
            Settings = new MdmTracesSettings();
        }

        protected override MdmTracesSettings GetSettings()
        {
            return Settings;
        }

        public MdmTracesSettings Settings
        {
            get;
            internal set;
        }
    }

    public static class TracesExtensions
    {
        /// <summary>
        /// Load Traces Settings from database inside an unit test transaction avoiding a mutual lock 
        /// (one transaction at a time in unit tests is allowed)
        /// </summary>
        /// <param name="uow"></param>
        /// <returns></returns>
        public static void ForceReloadFromDatabase(this IMdmTraces _, IMdmUnitOfWork uow)
        {
            MdmTracesFactoryStub.Instance.Settings = uow.Framework.LoadTracesSettings();
            MdmTracesFactoryStub.Instance.ForceReload();
        }
    }
}