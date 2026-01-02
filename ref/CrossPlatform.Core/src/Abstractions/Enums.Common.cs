using DBEnum;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    /// <summary>
    /// Language
    /// </summary>
    public enum TrnLanguage
    {
        /// <summary>
        /// Italian
        /// </summary>
        [DBValue("IT")]
        [TrnIsoCode("it-IT")]
        IT,
        /// <summary>
        /// English (United States)
        /// </summary>
        [DBValue("EN")]
        [TrnIsoCode("en-US")]
        EN,
        /// <summary>
        /// Chinese (simplified)
        /// </summary>
        [DBValue("ZH")]
        [TrnIsoCode("zh-CN")]
        ZH,
        /// <summary>
        /// Polish
        /// </summary>
        [DBValue("PL")]
        [TrnIsoCode("pl-PL")]
        PL,
        /// <summary>
        /// Spanish
        /// </summary>
        [DBValue("ES")]
        [TrnIsoCode("es-ES")]
        ES,
    }

    /// <summary>
    /// User status
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum TrnUserStatus
    {
        /// <summary>
        /// Enabled
        /// </summary>
        [DBValue("Y")]
        Enabled = 0,
        /// <summary>
        /// Disabled
        /// </summary>
        [DBValue("N")]
        Disabled = 2,
        /// <summary>
        /// First access: user will be prompted for password input
        /// </summary>
        [DBValue("X")]
        FirstAccess = 4,
    }

    public enum TrnSwFeatureKind
    {
        [DBValue("S")]
        Special,
        [DBValue("E")]
        Editing,
        [DBValue("C")]
        Content,
        [DBValue("X")]
        ExternalSoftware,
        [DBValue("M")]
        Menu,
        [DBValue("T")]
        Tree,
        [DBValue("H")]
        Hidden
    }
}