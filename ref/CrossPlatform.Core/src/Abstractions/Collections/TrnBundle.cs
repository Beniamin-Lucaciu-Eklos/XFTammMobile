namespace Terranova.CrossPlatform.Core.Abstractions.Collections
{
    public interface ITrnBundle : ITrnBundleDictionary
    {
        ITrnSerializableBundle TryGetSerializableItem(string key);

        void PutSerializableItem(string key, ITrnSerializableBundle value);

        ITrnBundle TryGetBundle(string key);
    }

    public abstract class TrnBundle : TrnBundleDictionary, ITrnBundle
    {
        /// <summary>
        /// TryGetSerializableItem
        /// </summary>
        /// <param name="key">string key</param>
        /// <returns>ITrnSerializableBundle</returns>
        public abstract ITrnSerializableBundle TryGetSerializableItem(string key);

        /// <summary>
        /// PutSerializableItem
        /// </summary>
        /// <param name="key">string key</param>
        /// <param name="value">ITrnSerializableBundle value</param>
        public abstract void PutSerializableItem(string key, ITrnSerializableBundle value);
 
        public abstract ITrnBundle TryGetBundle(string key);
    }
}