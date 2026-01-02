using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace Terranova.CrossPlatform.Core.Tests.Configuration;

public class WritableDbOptionsConsumer
{
    private readonly ITrnWritableOptions<DbOptions> _writableDbSettings;

    public WritableDbOptionsConsumer(ITrnWritableOptions<DbOptions> writableDbSettings)
    {
        _writableDbSettings = writableDbSettings;
    }

    public void Change(string value)
    {
        _writableDbSettings.Update(opt =>
        {
            opt.Name = value;
        });
    }
}
