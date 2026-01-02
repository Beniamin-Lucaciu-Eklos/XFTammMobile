using System;

namespace Terranova.CrossPlatform.Core.Abstractions.Collections
{
    public interface ITrnBundleFactory
    {
        string ReceiverKey { get; }
        Func<ITrnBundle> CreateBundle { get; }
        Func<ITrnSerializableBundle> CreateSerializableBundle { get; }
    }

    public abstract class TrnBundleFactory : ITrnBundleFactory
    {
        /// <summary>
        /// TrnBundleFactory
        /// </summary>
        /// <param name="createBundle">Func ITrnBundle createBundle</param>
        /// <param name="createSerializableBundle">Func ITrnSerializableBundle createSerializableBundle</param>
        protected TrnBundleFactory(Func<ITrnBundle> createBundle,
                                Func<ITrnSerializableBundle> createSerializableBundle)
        {
            CreateBundle = createBundle;
            CreateSerializableBundle = createSerializableBundle;
        }

        /// <summary>
        /// ReceiverKey
        /// </summary>
        public string ReceiverKey { get; }

        /// <summary>
        /// CreateBundle
        /// </summary>
        public Func<ITrnBundle> CreateBundle { get; }

        /// <summary>
        /// CreateSerializableBundle
        /// </summary>
        public Func<ITrnSerializableBundle> CreateSerializableBundle { get; }
    }
}
