using PersistentStore;
using System;
using System.Collections.Generic;

namespace SACObjects.Communications.Devices;

public abstract class BaseDevice : IBaseDevice
{
    /// <summary>
    /// Restituisce l'indirizzo del dispositivo (IP, numero telefono, ecc.)
    /// </summary>
    /// <param name="data">buffer con i dati da inviare</param>
    //public abstract string Address { get; }

    /// <summary>
    /// Tipo di connessione (GPRS, NB-IoT, RF)
    /// </summary>
    public ConnectionType ConnectionType { get; set; }

    /// <summary>
    /// Restituisce l'indirizzo locale del device di comunicazione (ad es. COM1 per un modem, 127.0.0.1:5001 per un socket, ecc.). Sostituisce 'Address'
    /// </summary>
    public virtual string LocalAddress
    {
        get
        {
            return "Undefined";
        }
    }

    /// <summary>
    /// Restituisce l'indirizzo remoto del dispositivo collegato (ad es. +393341234567 per un modem, 74.125.232.252 per un socket, ecc.)
    /// </summary>
    public virtual string RemoteAddress
    {
        get
        {
            return "Undefined";
        }
    }

    /// <summary>
    /// L'ID del device remoto collegato (ad es. PDR, POD, NIS ..)
    /// </summary>        
    //public string RemoteDeviceID; //ID (PDR, POD, NIS) - Quando il device viene assegnato ad un Protocollo deve essere settato ad 'Unknown' ed esplicitato dopo la Identification

    /// <summary>
    /// Invia il contenuto del buffer specificato
    /// </summary>
    /// <param name="data">buffer con i dati da inviare</param>
    public abstract void Send(byte[] data);

    /// <summary>
    /// Ricezione con attesa (con timeout) del numero di byte specificati.
    /// </summary>
    /// <param name="data">buffer con i dati ricevuti</param>
    /// <param name="expectedLen">numero di byte attesi</param>
    /// <param name="timeout">tempo massimo di attesa (mSec, 0 = infinito)</param>
    /// <returns>numero di byte effettivamente ricevuti</returns>
    public abstract int Receive(out byte[] data, int expectedLen, int timeout);

    /// <summary>
    /// Riceve i dati disponibile. Se nessun dato è disponibile attende un massimo di tempo.
    /// </summary>
    /// <param name="data">buffer per i dati da ricevere</param>
    /// <param name="timeout">eventuale timeout di attesa per un byte</param>
    /// <returns>numero di byte effettivamente ricevuti</returns>
    public virtual int Receive(out byte[] data, int timeout)
    {
        throw new NotImplementedException($"Method not available on {GetType()} class object");
    }

    /// <summary>
    /// Riceve un pacchetto delimitato da caratteri di inizio e fine trama. L'attesa in caso di assenza di ricezione è limitata dal timeout
    /// </summary>
    /// <param name="data">Buffer dei dati ricevuti compresi i delimitatori</param>
    /// <param name="byStartDelimiter">Valore di inizio trama, eventuali valori precedenti vengono scartati</param>
    /// <param name="byEndDelimiter">Valore di fine trama. Il suo arrivo dopo l'arrivo del valore di start determina la fine regolare del metodo</param>
    /// <param name="timeout">Tempo massimo di attesa in caso diassenza di ricezione</param>
    /// <returns>True in caso di ricezione corretta di un pacchetto, in caso di errore la variabile ErrorCode potrebbe contenere maggiori informazioni</returns>
    public virtual bool Receive(out byte[] data, byte byStartDelimiter, byte byEndDelimiter, int timeout)
    {
        throw new NotImplementedException($"Method not available on {GetType()} class object");
    }

    /// <summary>
    /// Riceve un pacchetto delimitato da caratteri di inizio e fine trama. L'attesa in caso di assenza di ricezione è limitata dal timeout
    /// </summary>
    /// <param name="data">Ritorna una lista di Buffer dei dati ricevuti compresi i delimitatori</param>
    /// <param name="byStartDelimiter">Valore di inizio trama, eventuali valori precedenti vengono scartati</param>
    /// <param name="byEndDelimiter">Valore di fine trama. Il suo arrivo dopo l'arrivo del valore di start determina la fine regolare del metodo</param>
    /// <param name="timeout">Tempo massimo di attesa in caso di assenza di ricezione</param>
    /// <returns>True in caso di ricezione corretta di un pacchetto, in caso di errore la variabile ErrorCode potrebbe contenere maggiori informazioni</returns>
    public virtual bool ReceiveMultiplePacketData(out List<byte[]> data, byte byStartDelimiter, byte byEndDelimiter, int Quantity, int timeout)
    {
        throw new NotImplementedException($"Method not available on {GetType()} class object");
    }

    /// <summary>
    /// Riceve un pacchetto delimitato da caratteri di inizio e fine trama. L'attesa in caso di assenza di ricezione è limitata dal timeout.
    /// I caratteri di inizio e fine trama non sono fissi ma variabili tra quelli passati.
    /// </summary>
    /// <param name="data">Buffer dei dati ricevuti compresi i delimitatori</param>
    /// <param name="byStartDelimiter">Array di valori di inizio trama, eventuali valori precedenti vengono scartati. In caso di array vuoto qualunque carattere è considerato valido</param>
    /// <param name="byEndDelimiter">Array di valori di fine trama. Il suo arrivo dopo l'arrivo del valore di start determina la fine regolare del metodo</param>
    /// <param name="timeout">Tempo massimo di attesa in caso diassenza di ricezione</param>
    /// <returns>True se la ricezione è avvenuta senza problemi, in caso di errore la variabile ErrorCode potrebbe contenere maggiori informazioni</returns>
    public virtual bool Receive(out byte[] data, byte[] byStartDelimiter, byte[] byEndDelimiter, int timeout)
    {
        throw new NotImplementedException($"Method not available on {GetType()} class object");
    }

    /// Metodo per ricevere dati dal socket racchiusi tra due delimitatori con possibilità che siano annidati ( es: {data1 {data2} {data3}} ).
    /// Eventuali dati ricevuti prima del delimitatore di start vengono scartati.
    /// I delimitatori SONO riportati nel buffer dei dati ricevuti
    /// </summary>
    /// <param name="data">buffer dei dati ricevuti</param>
    /// <param name="byStartDelimiter">byte delimitatore di inizio trama</param>
    /// <param name="byEndDelimiter">byte delimitatore di fine trama</param>
    /// <param name="timeout">Tempo di attesa in caso di assenza dati</param>
    /// <returns>True se un pacchetto è stato ricevuto senza errori</returns>
    public virtual bool ReceiveNestedDelimiter(out byte[] data, byte byStartDelimiter, byte byEndDelimiter, int timeout)
    {
        throw new NotImplementedException($"Method not available on {GetType()} class object");
    }

    /// <summary>
    /// Svuota il buffer di ricezione del device
    /// </summary>
    public virtual void DiscardInBuffer(int Timeout)
    {
        throw new NotImplementedException($"Method not available on {GetType()} class object");
    }

    /// <summary>
    /// Chiude il canale di comunicaione rilasciando le eventuali risorse in uso
    /// </summary>
    public abstract void CloseComm();

    /// <summary>
    /// Indica se e' presente un messaggio iniziale (ha senso solo nelle comunicazioni
    /// via SMS, quando la comunicazione inizia con la ricezione di un SMS da remoto)
    /// </summary>
    /// <returns>true se messaggio iniziale presente, false (default) altrimenti</returns>
    public virtual bool HasInitMessage() { return false; }

    //Rinominare il seguente in remoteID?
    public string sHeaderLog { get; set; } = "Unknown"; //ID (PDR, POD, NIS ....) del dispositivo remoto con cui è in comunicazione il device

    public int ErrorCode { get; protected set; } //Per ora è praticamente inutilizzato
}
