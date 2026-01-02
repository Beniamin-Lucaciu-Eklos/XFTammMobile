namespace Terranova.Tamm.Abstractions.Devices;

public class ItronGallusFirmwareVersion : DeviceFirmwareVersion
{
    /// <summary>
    /// Supporto alla gestione delle versioni FW
    /// </summary>
    /// <param name="versions">Sequenza di FW disponibili sul device memorizzati in formato standard (separati da <see cref="Separator"/>)</param>
    public ItronGallusFirmwareVersion(string versions)
        : base(0, versions)
    {
    }

    public override bool Renew(string versions)
    {
        _innerVersions = null;
        if (string.IsNullOrEmpty(versions))
            return false;
        //FORMATO STANDARD
        //Versione memorizzata in anagrafica come sequenza di cifre decimali separate da punto
        //Versioni FW di elementi differenti sono separate dal carattere '/' ed occorre specificare su quale di queste occorre effettuare i test
        //Esempio "1.09/2.24"
        string[] parts = versions.Split('/', '-'); //<-- Prevede anche il '-' perché alcuni dispositivi sono 024-116/0.000 (la vf del modem è stata spostata nel primo OBIS ed il secondonon è significativo)
        if (parts.Length <= _index)
            return false;
        _innerVersions = ExtractVersion(parts[_index]);
        return true;
    }
}