using Microsoft.Extensions.Configuration;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;

namespace Terranova.CrossPlatform.Mobile.Core.App;

public class TrnMobileAppOptions : TrnAppOptions,
                                    ITrnAcquireService<TrnMobileAppOptions>,
                                    ITrnCloneService<TrnMobileAppOptions>
{
    public override TrnAppOptions Acquire(TrnAppOptions other)
    {
        if (other is not null)
        {
            if (other is TrnMobileAppOptions)
            {
                return Acquire((TrnMobileAppOptions)other);
            }
            else
            {
                base.Acquire(other);
            }
        }

        return this;
    }

    public TrnMobileAppOptions Acquire(TrnMobileAppOptions other)
    {
        if (other is not null && other != this)
        {
            base.Acquire(other);
        }

        return this;
    }

    public new TrnMobileAppOptions Clone()
    {
        return new TrnMobileAppOptions().Acquire(this);
    }
}