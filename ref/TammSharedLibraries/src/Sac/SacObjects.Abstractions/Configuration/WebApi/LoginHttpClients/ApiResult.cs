using System.Collections.Generic;

namespace SACObjects.Abstractions.Configuration.WebApi.LoginHttpClients;

public class ApiResult
{
    public int NumeroIdTltAggiornati { get; set; }
    public int NumeroIdTltScartati { get; set; }
    public List<Errori> ListaErrori { get; set; }
    public string apiSessionToken { get; set; }   //Token di sessione, risposta ricevuta dal client di login
}