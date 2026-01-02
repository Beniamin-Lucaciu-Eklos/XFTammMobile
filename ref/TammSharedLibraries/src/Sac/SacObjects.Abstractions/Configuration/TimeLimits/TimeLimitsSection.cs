using System.Configuration;

namespace SACObjects.Abstractions.Configuration.TimeLimits;

//TMBL [SHARING TimeLimitsSection]
internal class TimeLimitsSection : ConfigurationSection
{
    [ConfigurationProperty("", IsDefaultCollection = true)]
    [ConfigurationCollection(typeof(TimeLimitsCollection), AddItemName = "limits")]
    public TimeLimitsCollection Limits => (TimeLimitsCollection)this[""];

    // optionally add convenience accessors to the `Foos` collection
}