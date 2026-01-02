using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class HandHeldInfoV1 : ITrnAcquireService<HandHeldInfoV1>
    {
        /// <summary>
        /// Brand
        /// </summary>
        public string Brand { get; set; }

        /// <summary>
        /// Model
        /// </summary>
        public string Model { get; set; }

        /// <summary>
        /// Os version
        /// </summary>
        public string OsVersion { get; set; }

        /// <summary>
        /// Serial number
        /// </summary>
        public string SerialNumber { get; set; }

        /// <summary>
        /// IMEI
        /// </summary>
        public string Imei { get; set; }

        /// <summary>
        /// Description
        /// </summary>
        public string Description { get; set; }

        public HandHeldInfoV1 Acquire(HandHeldInfoV1 other)
        {
            if (other is not null && other != this)
            {
                Brand = other.Brand;

                Model = other.Model;

                OsVersion = other.OsVersion;

                SerialNumber = other.SerialNumber;

                Imei = other.Imei;

                Description = other.Description;
            }

            return this;
        }
    }
}
