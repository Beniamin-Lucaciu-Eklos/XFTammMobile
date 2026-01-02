using System;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.App;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public class MdmHealthFactoryStub : MdmHealthFactory
    {
        private static readonly Lazy<MdmHealthFactoryStub> _instance = new Lazy<MdmHealthFactoryStub>(() => new MdmHealthFactoryStub());
        public static new MdmHealthFactoryStub Instance => _instance.Value;

        public int TaskDelayThresholdDeltaSec
        {
            get => _taskDelayThresholdDeltaSec;
            set => _taskDelayThresholdDeltaSec = value;
        }

        private int _taskDelayThresholdDeltaSec = 0;

        private MdmHealthFactoryStub()
        {
            Settings = new MdmHealthSettings();
        }

        protected override MdmHealthSettings GetSettings()
        {
            Settings.TaskDelayThresholdDeltaSec = _taskDelayThresholdDeltaSec;

            return Settings;
        }

        public MdmHealthSettings Settings
        {
            get;
            internal set;
        }
    }

    public static class HealthExtensions
    {
        /// <summary>
        /// Load Health Settings from database inside an unit test transaction avoiding a mutual lock 
        /// (one transaction at a time in unit tests is allowed)
        /// </summary>
        /// <param name="uow"></param>
        /// <returns></returns>
        public static void ForceReloadFromDatabase(this IMdmHealth _, IMdmUnitOfWork uow)
        {
            MdmHealthFactoryStub.Instance.Settings = uow.Framework.LoadHealthSettings();
            MdmHealthFactoryStub.Instance.ForceReload();
        }
    }
}