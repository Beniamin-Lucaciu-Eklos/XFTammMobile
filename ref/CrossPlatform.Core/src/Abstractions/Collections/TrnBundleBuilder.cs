using System;

namespace Terranova.CrossPlatform.Core.Abstractions.Collections
{
    public interface ITrnBundleBuilder<TBundle> where TBundle : ITrnBundleDictionary
    {
        TBundle Bundle { get; }
    }

    public abstract class TrnBundleDictionaryBuilder<TBundle> : ITrnBundleBuilder<TBundle>
        where TBundle : ITrnBundleDictionary
    {
        private readonly Lazy<TBundle> _lazy;

        /// <summary>
        /// TrnBundleDictionaryBuilder
        /// </summary>
        /// <param name="bundleFactory">ITrnBundleFactory bundleFactory</param>
        protected TrnBundleDictionaryBuilder(ITrnBundleFactory bundleFactory)
        {
            BundleFactory = bundleFactory;
            _lazy = GetLazy();
        }

        protected abstract Lazy<TBundle> GetLazy();

        /// <summary>
        /// Bundle
        /// </summary>
        public TBundle Bundle => _lazy.Value;

        protected ITrnBundleFactory BundleFactory { get; }
    }

    public abstract class TrnBundleBuilder : TrnBundleDictionaryBuilder<ITrnBundle>
    {
        /// <summary>
        /// TrnBundleBuilder
        /// </summary>
        /// <param name="bundleFactory">ITrnBundleFactory bundleFactory</param>
        protected TrnBundleBuilder(ITrnBundleFactory bundleFactory)
            : base(bundleFactory)
        {
        }
        
        protected override Lazy<ITrnBundle> GetLazy()
        {
            return new Lazy<ITrnBundle>(() => BundleFactory.CreateBundle());
        }
    }

    public abstract class TrnSerializableBundleBuilder : TrnBundleDictionaryBuilder<ITrnSerializableBundle>
    {
        /// <summary>
        /// TrnSerializableBundleBuilder
        /// </summary>
        /// <param name="bundleFactory">ITrnBundleFactory bundleFactory</param>
        protected TrnSerializableBundleBuilder(ITrnBundleFactory bundleFactory)
            : base(bundleFactory)
        {
        }

        protected override Lazy<ITrnSerializableBundle> GetLazy()
        {
            return new Lazy<ITrnSerializableBundle>(() => BundleFactory.CreateSerializableBundle());
        }
    }
}