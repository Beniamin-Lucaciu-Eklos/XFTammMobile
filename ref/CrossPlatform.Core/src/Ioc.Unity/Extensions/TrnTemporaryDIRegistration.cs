//using System;
//using Terranova.CrossPlatform.Core.Abstractions;
//using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

//namespace Terranova.CrossPlatform.Core.Ioc.Unity
//{
//    /// <summary>
//    /// Register a class in the DI and when disposed it restore the registration to the specified class.
//    /// </summary>
//    /// <typeparam name="TBase">The interface to register</typeparam>
//    /// <typeparam name="TReg">The class to instance while using this temporary registration</typeparam>
//    /// <typeparam name="TRestoreReg">The registration class to restore after this temporary registration is disposed</typeparam>
//    public class TrnTemporaryDIRegistration<TBase, TReg, TRestoreReg> : IDisposable
//        where TReg : TBase
//        where TRestoreReg : TBase
//    {
//        // Track whether Dispose has been called.
//        private bool disposed = false;

//        private IServiceCollection _services;

//        public TrnTemporaryDIRegistration(IServiceCollection services)
//        {
//            _services = services;
//            _services.RegisterType<TBase, TReg>();
//        }

//        public void Dispose()
//        {
//            Dispose(disposing: true);
//            GC.SuppressFinalize(this);
//        }

//        protected virtual void Dispose(bool disposing)
//        {
//            if (!disposed)
//            {
//                _services.RegisterType<TBase, TRestoreReg>();

//                disposed = true;
//            }
//        }
//    }
//}