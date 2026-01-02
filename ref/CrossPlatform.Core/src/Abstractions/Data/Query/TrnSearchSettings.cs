using System.Runtime.Serialization;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    /// <summary>
    /// Search settings
    /// </summary>
    [DataContract]
    public abstract class TrnSearchSettings
    {
        protected TrnSearchSettings(int maxItems, int maxValueAssignableToMaxItems)
        {
            MaxValueAssignableToMaxItems = maxValueAssignableToMaxItems;
            MaxItems = maxItems;
        }

        private int ComputeValidMaxItems(int maxItems)
        {
            if (maxItems > MaxValueAssignableToMaxItems)
                return MaxValueAssignableToMaxItems;
            else
                return maxItems;
        }

        private int _maxItems;
        /// <summary>
        /// Maximum number of rows that can be returned
        /// </summary>
        [DataMember]
        public int MaxItems
        {
            get { return _maxItems; }
            set { _maxItems = ComputeValidMaxItems(value); }
        }

        /// <summary>
        /// Maximum value assignable to MaxItems
        /// </summary>
        [IgnoreDataMember]
        public int MaxValueAssignableToMaxItems { get; protected set; }
    }
}