namespace Terranova.EIP.Plugin.MDM.DAL.ORM.LHOEX
{
    //public class LHOEX
    //{
    //    public string IDN { get; set; }

    //    public string CODUTE { get; set; }

    //    /// <summary>
    //    /// data + ora : 01, ..., 25 (NOT NULL)
    //    /// </summary>
    //    public string DHH { get; set; }

    //    /// <summary>
    //    /// Servizio
    //    /// </summary>
    //    public MdmServiceKind KS { get; set; }

    //    /// <summary>
    //    /// Data + ora Aggiornamento
    //    /// </summary>
    //    public string UPD { get; set; }

    //    /// <summary>
    //    /// Flag di stato
    //    /// </summary>
    //    public string FEX { get; set; }

    //    public double? W1 { get; set; }

    //    public double? W2 { get; set; }

    //    /// <summary>
    //    /// Totalizzatore volume corretto
    //    /// </summary>
    //    public double? W3 { get; set; }

    //    /// <summary>
    //    /// Totalizzatore volume misurato
    //    /// </summary>
    //    public double? W4 { get; set; }

    //    /// <summary>
    //    /// Unità in errore
    //    /// </summary>
    //    public double? W5 { get; set; }

    //    public double? OH245 { get; set; }

    //    public double? OH145 { get; set; }

    //    public double? OH230 { get; set; }

    //    public double? OH130 { get; set; }

    //    public double? OH115 { get; set; }

    //    public double? OH215 { get; set; }

    //    public double? OH200 { get; set; }

    //    public double? OH100 { get; set; }

    //    public string OUM { get; set; }

    //    public double? CCK { get; set; }

    //    public string DVL100 { get; set; }

    //    public string DVL115 { get; set; }

    //    public string DVL130 { get; set; }

    //    public string DVL145 { get; set; }

    //    public string DVL200 { get; set; }

    //    public string DVL215 { get; set; }

    //    public string DVL230 { get; set; }

    //    public string DVL245 { get; set; }

    //    public string XUO { get; set; }

    //    public string TOL { get; set; }

    //    public override string ToString()
    //    {
    //        return new TrnStringBuilder()
    //            .Add(nameof(IDN), IDN)
    //            .Add(nameof(KS), KS.GetDbValue())
    //            .Add(nameof(XUO), XUO)
    //            .Add(nameof(CODUTE), CODUTE)
    //            .Add(nameof(DHH), DHH)
    //            .If(KS == MdmServiceKind.Gas, x =>
    //                  x.Add(nameof(W1), W1)
    //                  .Add(nameof(W2), W2)
    //                  .Add(nameof(W3), W3)
    //                  .Add(nameof(W4), W4)
    //                  .Add(nameof(W5), W5)
    //                  .Add(nameof(FEX), FEX))
    //            .If(KS == MdmServiceKind.Electric, x =>
    //                x.Add(nameof(OH100), OH100)
    //                .Add(nameof(OH115), OH115)
    //                .Add(nameof(OH130), OH130)
    //                .Add(nameof(OH145), OH145)
    //                .Add(nameof(OH200), OH200)
    //                .Add(nameof(OH215), OH215)
    //                .Add(nameof(OH230), OH230)
    //                .Add(nameof(OH245), OH245));
    //    }
    //}
}