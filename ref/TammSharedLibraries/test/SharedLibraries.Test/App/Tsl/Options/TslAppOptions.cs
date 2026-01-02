using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class TslAppOptions : TrnAppOptions, ITrnAcquireService<TslAppOptions>, ITrnCloneService<TslAppOptions>
{
    public TslAppOptions Acquire(TslAppOptions other)
    {
        if (other is not null && other != this)
        {
            base.Acquire(other);

            CustomAppSetting = other.CustomAppSetting;
        }

        return this;
    }

    public override TrnAppOptions Acquire(TrnAppOptions other)
    {
        if (other is not null)
        {
            if (other is TslAppOptions)
            {
                return Acquire((TslAppOptions)other);
            }
            else
                return base.Acquire(other);
        }

        return this;
    }


    public new TslAppOptions Clone()
    {
        return new TslAppOptions().Acquire(this);
    }

    public const string SectionKey = nameof(TslAppOptions);

    public const string ApplicationName = $"Terranova.Tamm.SharedLibraries.{nameof(TslApplicationFake)}";

    public string CustomAppSetting { get; set; }
}