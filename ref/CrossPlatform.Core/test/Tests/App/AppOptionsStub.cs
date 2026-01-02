using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;

namespace Terranova.CrossPlatform.Core.Tests.App;

public class AppOptionsStub : TrnAppOptions, ITrnAcquireService<AppOptionsStub>, ITrnCloneService<AppOptionsStub>
{
    public AppOptionsStub Acquire(AppOptionsStub other)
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
            if (other is AppOptionsStub)
            {
                return Acquire((AppOptionsStub)other);
            }
            else
                return base.Acquire(other);
        }

        return this;
    }


    public new AppOptionsStub Clone()
    {
        return new AppOptionsStub().Acquire(this);
    }

    public const string SectionKey = nameof(AppOptionsStub);

    public const string ApplicationName = $"Terranova.CrossPlatform.Core.{nameof(ApplicationStub)}";

    public string CustomAppSetting { get; set; }
}