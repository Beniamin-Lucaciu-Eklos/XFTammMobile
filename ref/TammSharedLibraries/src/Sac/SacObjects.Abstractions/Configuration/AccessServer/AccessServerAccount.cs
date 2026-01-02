namespace SACObjects.Abstractions.Configuration.AccessServer;

public class AccessServerAccount
{
    internal AccessServerAccount Acquire(AccessServerAccountElement other)
    {
        if (other is not null)
        {
            Addr = other.Addr;
            Disco = other.Disco;
            Name = other.Name;
        }

        return this;
    }

    public string Addr { get; set; }

    public string Disco { get; set; }

    public string Name { get; set; }
}