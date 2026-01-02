using Terranova.EIP.Multiprocess.DependencyInjection;
using Terranova.EIP.Plugin.MDM.App;
using Unity;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public class MdmAppRegisterStub : MdmAppRegister
    {
        public MdmAppRegisterStub()
        {
            if (!MdmApplicationStub.IsRegistered(DIGlobal.Container))
            {
                DIGlobal.Register(typeof(MdmAppRegisterStub).Assembly);
                Register(DIGlobal.Container);
            }
        }

        public static void Ensure()
        {
            _ = new MdmAppRegisterStub();
        }

        public override void Register(IUnityContainer container)
        {
            MdmApplicationStub.Ensure(container);
        }
    }
}