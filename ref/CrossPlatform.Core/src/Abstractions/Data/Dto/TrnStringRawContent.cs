namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public abstract class TrnStringRawContent : ITrnDto
    {
        /// <summary>
        /// Content format
        /// </summary>
        [TrnMap(TrnProperty.Format)]
        public TrnStringRawContentFormat Format { get; set; }

        /// <summary>
        /// Raw Content in the specified format
        /// </summary>
        [TrnMap(TrnProperty.Raw)]
        public string Raw { get; set; }
    }
}
