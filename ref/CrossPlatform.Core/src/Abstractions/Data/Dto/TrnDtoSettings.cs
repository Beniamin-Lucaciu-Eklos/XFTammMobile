namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public class TrnDtoSettings
    {
        public TrnDtoSettings() 
        {
        }

        protected TrnDtoSettings(bool withTerranovaJsonDefaults = true)
        {
            if (withTerranovaJsonDefaults)
                Json = TrnJsonSettings.Default;
            else
                Json = TrnJsonSettings.Legacy;
        }

        /// <summary>
        /// Default withTerranovaJsonDefaults
        /// </summary>
        public static TrnDtoSettings Default => new TrnDtoSettings(true);

        /// <summary>
        /// Legacy
        /// </summary>
        public static TrnDtoSettings Legacy => new TrnDtoSettings(false);

        /// <summary>
        /// Json Options
        /// </summary>
        public virtual TrnJsonSettings Json { get; set; }
    }
}