using Quartz.Util;

namespace Terranova.CrossPlatform.Core.Tests.Configuration;

public class DbOptionsRepository
{
    public const string OldName = "Pippo";

    private static readonly DbOptions _settings = new DbOptions();

    public DbOptions Load()
    {
        if (_settings.Name.IsNullOrWhiteSpace())
        {
            _settings.Name = OldName;
            _settings.Enabled = true;
        }

        return _settings.Clone();
    }

    public void Save(DbOptions settings)
    {
        _settings.Acquire(settings);
    }
}
