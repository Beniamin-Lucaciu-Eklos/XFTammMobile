using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace Terranova.CrossPlatform.Core.Tests.Configuration;

public class FileWritableSettingsConsumer
{
    private readonly ITrnFileWritableOptions<DbOptions> _writableDbOptions;

    public FileWritableSettingsConsumer(ITrnFileWritableOptions<DbOptions> writableDbOptions)
    {
        _writableDbOptions = writableDbOptions;
    }

    public void Change(string value)
    {
        _writableDbOptions.Update(opt =>
        {
            opt.Name = value;
        });
    }
}
