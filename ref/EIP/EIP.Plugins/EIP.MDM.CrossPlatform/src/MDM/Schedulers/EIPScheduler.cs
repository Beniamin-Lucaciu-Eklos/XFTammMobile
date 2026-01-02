using Terranova.EIP.Model.BusinessObject;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.App;
using TUFramework.Logging;

namespace Terranova.EIP.Plugin.MDM
{
    public partial class EIPScheduler : Model.SchedulerPluginFunction
    {
        public EIPScheduler(string eipIdn, Model.Common.ECDataProvider provider, LoggerManager logger, ThreadCollection threads)
            : base(eipIdn, provider, logger, threads)
        { }

        private IMdmUnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = GetContext();
            return DependencyResolverV1.GetMdmV1UnitOfWork(context);
        }

        private IMdmContext GetContext()
        {
            IMdmContext context = MdmApplication.Current.ContextFactory.Create(ECIDN);
            return context;
        }
    }
}