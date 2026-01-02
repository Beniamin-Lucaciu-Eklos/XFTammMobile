using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM
{
    public interface IWebDeviceReducedV1
    {
        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// TAMM Telereading field
        /// </summary>
        public string IDTLT { get; set; }

        /// <summary>
        /// Serial
        /// </summary>
        public string MSE_CODMSE { get; set; }

        /// <summary>
        /// Key table KMTE
        /// </summary>
        public MdmMeterCategoryForElectricServiceKind METERCAT { get; set; }

        /// <summary>
        /// Class
        /// </summary>
        public double? CLM { get; set; }

        /// <summary>
        /// (MTM)
        /// </summary>
        public string MTM_TTM { get; set; }

        /// <summary>
        /// (KMTE)
        /// </summary>
        public string KMTE_CODMTE { get; set; }

        /// <summary>
        /// Service Key: G = Gas, E = Electricity, H = Water, T = Heating, etc.
        /// </summary>
        public MdmServiceKind KS { get; set; }

        /// <summary>
        /// (XLUT) - Meter - Protocol Description
        /// </summary>
        public string PROTOCOL { get; set; }
    }
}
