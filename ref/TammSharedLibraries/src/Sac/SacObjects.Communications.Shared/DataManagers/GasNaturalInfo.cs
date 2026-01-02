using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class GasNaturalInfo
    {
        private static ReadOnlyDictionary<string, Dictionary<string, OutType>> MessagesDictionary = new ReadOnlyDictionary<string, Dictionary<string, OutType>>( new Dictionary<string, Dictionary<string, OutType>>()
        {
            ["e_lc"] = new Dictionary<string, OutType>
            {
                ["vb"] = OutType.Tot_Vm,    //Volumen bruto. Representa el totalizador de volumen bruto o de línea.
                ["vn"] = OutType.Tot_Vb,    //Volumen corregido.
                ["db"] = OutType.Tot_Vm_h,  //Acumulado de volumen bruto a lo largo de la última hora.
                ["dn"] = OutType.Tot_Vb_h,  //Acumulado de volumen corregido a lo largo de la última hora.
                ["qb"] = OutType.Qm,        //Caudal de volumen bruto.
                ["qn"] = OutType.Qb,        //Caudal de volumen corregido.
                ["eb"] = OutType.None,      //Totalizador de volumen bruto por hora mientras se reciba la @(ALLARME) del conversor.
                ["en"] = OutType.None,      //Totalizador de volumen normalizado mientras se reciba la @ del conversor.
                ["pm"] = OutType.P_h,       //Presión media por hora.
                ["tm"] = OutType.T_h,       //Temperatura media por hora.
                ["nt"] = OutType.None
            },
            ["e_tl"] = new Dictionary<string, OutType>
            {
                ["vb"] = OutType.Tot_Vm,     //Volumen bruto. Representa el totalizador de volumen bruto o de línea.
                ["vn"] = OutType.Tot_Vb,     //Volumen corregido.
                ["db"] = OutType.Tot_Vm_g,   //Acumulado diario de volumen bruto.  
                ["dn"] = OutType.Tot_Vb_g,   //Acumulado diario de volumen corregido.
                ["eb"] = OutType.None,       //Totalizado de volumen bruto de valores recibidos con el valor de '@'.(ALLARME)
                ["en"] = OutType.None,       //Totalizado de volumen corregido de valores recibidos con el valor de '@'.
                ["vx"] = OutType.None,       //Valor máximo de volumen bruto por hora.
                ["vy"] = OutType.None,       //Valor máximo de volumen corregido por hora.
                ["qx"] = OutType.None,       //Valor máximo del caudal bruto por hora.
                ["qy"] = OutType.Qbc_max_h,  //Valor máximo del caudal corregido por hora.
                ["bx"] = OutType.None,       //Valor mínimo de volumen bruto por hora.
                ["by"] = OutType.None,       //Valor mínimo de volumen corregido distinto de 0 por hora.
                ["kx"] = OutType.None,       //Valor mínimo distinto de 0 del caudal bruto por hora.
                ["ky"] = OutType.None        //Valor mínimo distinto de 0 del caudal corregido por hora.
            },
            ["e_lcc"] = new Dictionary<string, OutType>
            {
                ["vb"] = OutType.Tot_Vm,       //Totalizador de volumen bruto. Esun valor de doble precisión, se envía como un entero largo de 64 bits.
                ["vn"] = OutType.Tot_Vb,       //Totalizador de volumen corregido. Esun valor de doble precisión, se envía como un entero largo de 64 bits.
                ["e"] = OutType.None,          //Totalizador de energia. Esun valor de doble precisión, se envía como un entero largo de 64 bits.
                ["veb"] = OutType.None,        //Totalizador de volumen bruto en error. Es un valor de doble precisión, se envía como un entero largo de 64 bits.
                ["ven"] = OutType.None,        //Totalizador de volumen corregido en error. Es un valor de doble precisión, se envía como un entero largo de 64 bits.
                ["ee"] = OutType.None,         //Totalizador de energia en error. Es un valor de doble precisión, se envía como un entero largo de 64 bits.
                ["cfv"] = OutType.None,        //Coeficiente cfv
                ["z"] = OutType.None,          //Factor de compresibilidad del gas
                ["met"] = OutType.CH4C,        //molar de metano (Credo che sia un valore orario)
                ["eta"] = OutType.None,        //molar de etano (Credo che sia un valore orario)
                ["pro"] = OutType.None,        //molar de propano (Credo che sia un valore orario)
                ["ibu"] = OutType.None,        //molar de iso-butano (Credo che sia un valore orario)
                ["nbu"] = OutType.None,        //molar de normal-butano (Credo che sia un valore orario)
                ["ipe"] = OutType.None,        //molar de iso-pentano (Credo che sia un valore orario)
                ["npe"] = OutType.None,        //molar de normal-pentano (Credo che sia un valore orario)
                ["c6"] = OutType.None,         //molar de normal-exano (Credo che sia un valore orario)
                ["h2"] = OutType.H2C,          //molar de normal-hidrogeno (Credo che sia un valore orario)
                ["n2"] = OutType.N2C,          //molar de nitrógeno (Credo che sia un valore orario)
                ["co2"] = OutType.CO2C,        //molar de dióxido de carbono (Credo che sia un valore orario)
                ["pcs"] = OutType.PCS,         //Poder calorífico superior (Credo che sia un valore orario)
                ["pci"] = OutType.None,        //Poder calorífico inferior (Credo che sia un valore orario)
                ["den"] = OutType.GASDENSITY,  //Densidad relativa del gas (Credo che sia un valore orario)
                ["db"] = OutType.Tot_Vm_h,     //Acumulado de volumen bruto a lo largo de la última hora. Número de coma flotante positivo. La coma decimal se envía como un punto.
                ["dn"] = OutType.Tot_Vb_h,     //Acumulado de volumen corregido a lo largo de la última hora. Número de coma flotante positivo. La coma decimal se envía como un punto.
                ["eh"] = OutType.None,         //Acumulado de energia a lo largo de la última hora. Número de coma flotante positivo. La coma decimal se envía como un punto.
                ["qb"] = OutType.Qm_1h,        //Caudal de volumen bruto. Número de coma flotante positivo. La coma decimal se envía como un punto.
                ["qn"] = OutType.Qb_h,         //Caudal de volumen corregido. Número de coma flotante positivo. La coma decimal se envía como un punto.
                ["eb"] = OutType.None,         //Acumulado de volumen bruto en error a lo largo de la última hora.. Número de coma flotante positivo. La coma decimal se envía como un punto.
                ["en"] = OutType.None,         //Acumulado de volumen corregido en error a lo largo de la última hora.. Número de coma flotante positivo. La coma decimal se envía como un punto.
                ["eeh"] = OutType.None,        //Acumulado de energia en error a lo largo de la última hora.. Número de coma flotante positivo. La coma decimal se envía como un punto.
                ["pm"] = OutType.P_h,          //Presión media.
                ["tm"] = OutType.T_h,          //Temperatura media.
                ["qbh"] = OutType.None,        //Valor máximo de caudal bruto registrado.
                ["qnh"] = OutType.Qbc_max_h,   //Valor máximo de caudal normalizado registrado.
                ["qbl"] = OutType.None,        //Valor minimo de caudal bruto registrado.
                ["qnl"] = OutType.None,        //Valor minimo de caudal normalizado registrado.
                ["imp"] = OutType.PesoImpulsi_Vm,   //Factor de entrada de pulsos desde la turbina.
                ["zeq"] = OutType.None,        //Ecuación de cálculo de compresibilidad. 0:PT, 1:NX19, 3:ISO 12213-3(SGERG88), 4:otros
                ["dbd"] = OutType.Tot_Vm_g,    //Acumulado de volumen bruto a lo largo del último día. Número de coma flotante positivo. La coma decimal se envía como un punto.
                ["dnd"] = OutType.Tot_Vb_g,    //Acumulado de volumen corregido a lo largo del último día. Número de coma flotante positivo. La coma decimal se envía como un punto.
                ["ehd"] = OutType.None,        //energía acumulada diaria
                ["ebd"] = OutType.Tot_Vme_g,   //Acumulado de volumen bruto por día mientras se reciba la @ del conversor. Número entero positivo de hasta ocho dígitos.
                ["dbm"] = OutType.None,        //Tot_Vme_pf?        //Acumulado de volumen bruto a lo largo del último mes. Número de coma flotante positivo.
                ["dnm"] = OutType.None,        //Tot_Vbe_pf?        //Acumulado de volumen corregido a lo largo del último mes. Número de coma flotante positivo.
                ["ehm"] = OutType.None,        //energía acumulada mensual
                ["ebm"] = OutType.None         //Acumulado de volumen bruto mensual mientras se reciba la @ del conversor. Número entero positivo de hasta ocho dígitos.
            },
            ["e_tcc"] = new Dictionary<string, OutType>
            {
                ["vb"] = OutType.Tot_Vm,       //Totalizador de volumen bruto. Es un valor de doble precisión, se envía como un entero largo de 64 bits.
                ["vn"] = OutType.Tot_Vb,       //Totalizador de volumen corregido. Es un valor de doble precisión, se envía como un entero largo de 64 bits.
                ["e"] = OutType.None,          //Totalizador de energia. Esun valor de doble precisión, se envía como un entero largo de 64 bits.
                ["veb"] = OutType.None,        //Totalizador de volumen bruto en error. Es un valor de doble precisión, se envía como un entero largo de 64 bits.
                ["ven"] = OutType.None,        //Totalizador de volumen corregido en error. Es un valor de doble precisión, se envía como un entero largo de 64 bits.
                ["ee"] = OutType.None,         //Totalizador de energia en error. Es un valor de doble precisión, se envía como un entero largo de 64 bits.
                ["met"] = OutType.CH4C,        //molar de metano (Credo che sia un valore giornaliero)
                ["eta"] = OutType.None,        //molar de etano (Credo che sia un valore giornaliero)
                ["pro"] = OutType.None,        //molar de propano (Credo che sia un valore giornaliero)
                ["ibu"] = OutType.None,        //molar de iso-butano (Credo che sia un valore giornaliero)
                ["nbu"] = OutType.None,        //molar de normal-butano (Credo che sia un valore giornaliero)
                ["ipe"] = OutType.None,        //molar de iso-pentano (Credo che sia un valore giornaliero)
                ["npe"] = OutType.None,        //molar de normal-pentano (Credo che sia un valore giornaliero)
                ["c6"] = OutType.None,         //molar de normal-exano (Credo che sia un valore giornaliero)
                ["h2"] = OutType.H2C,          //molar de normal-hidrogeno (Credo che sia un valore giornaliero)
                ["n2"] = OutType.N2C,          //molar de nitrógeno (Credo che sia un valore giornaliero)
                ["co2"] = OutType.CO2C,        //molar de dióxido de carbono (Credo che sia un valore giornaliero)
                ["pcs"] = OutType.PCS,         //Poder calorífico superior (Credo che sia un valore giornaliero)
                ["pci"] = OutType.None,        //Poder calorífico inferior (Credo che sia un valore giornaliero)
                ["den"] = OutType.GASDENSITY,  //Densidad relativa del gas (Credo che sia un valore giornaliero)
                ["db"] = OutType.Tot_Vm_g,     //Acumulado de volumen bruto a lo largo del dia. Número de coma flotante positivo. La coma decimal se envía como un punto.
                ["dn"] = OutType.Tot_Vb_g,     //Acumulado de volumen corregido a lo largo del dia. Número de coma flotante positivo. La coma decimal se envía como un punto.
                ["eh"] = OutType.None,         //Acumulado de energia a lo largo de le dia. Número de coma flotante positivo. La coma decimal se envía como un punto.
                ["eb"] = OutType.Tot_Vme_g,    //Acumulado de volumen bruto en error a lo largo de le dia. Número de coma flotante positivo. La coma decimal se envía como un punto.
                ["en"] = OutType.None,         //Acumulado de volumen corregido en error a lo largo de le dia. Número de coma flotante positivo. La coma decimal se envía como un punto.
                ["dee"] = OutType.None,        //Acumulado de energia en error a lo largo de le dia. Número de coma flotante positivo. La coma decimal se envía como un punto.
                ["pm"] = OutType.None,         //Presión media. La coma decimal se envía como un punto.
                ["tm"] = OutType.None,         //Temperatura media. La coma decimal se envía como un punto.
                ["vx"] = OutType.None,         //Valor máximo de volumen bruto por hora. Número entero positivo de hasta ocho dígitos.
                ["vy"] = OutType.None,         //Valor máximo de volumen corregido por hora. Número entero positivo de hasta ocho dígitos.
                ["qx"] = OutType.None,         //Valor máximo del caudal bruto por hora. Número de coma flotante positivo. La coma decimal se envía como un punto.
                ["qy"] = OutType.Qbc_max_h,    //Valor máximo del caudal corregido por hora. Número de coma flotante positivo. La coma decimal se envía como un punto.
                ["bx"] = OutType.None,         //Valor mínimo de volumen bruto por hora. Número entero positivo de hasta ocho dígitos.
                ["by"] = OutType.None,         //Valor mínimo de volumen corregido distinto de 0 por hora. Número entero positivo de hasta ocho dígitos.
                ["kx"] = OutType.None,         //Valor mínimo distinto de 0 del caudal bruto por hora. Número de coma flotante positivo. La coma decimal se envía como un punto.
                ["ky"] = OutType.None,         //Valor mínimo distinto de 0 del caudal corregido por hora. Número de coma flotante positivo. La coma decimal se envía como un punto.
                ["twfb"] = OutType.None,       //factor de representación del volumen bruto
                ["twfn"] = OutType.None,       //factor de representación del volumen bruto
                ["twfe"] = OutType.None        //factor de representación del volumen bruto
            }
        });
        public static OutType GetOutType(string messageType, string attribute)
        {
            try
            {
                return (MessagesDictionary[messageType])[attribute];
            }
            catch (KeyNotFoundException)
            {
                LoggerManager.Info($"messaggio '{messageType}' o attributo '{attribute}' non presenti");
            }
            return OutType.None;
        }

        public class GNPacket
        {
            public string msgType = string.Empty;
            public string remoteID = string.Empty;
            public string meterID = string.Empty;
            public string dateTime = string.Empty;
            public Dictionary<string, string> dataDict;

            public GNPacket()
            {
                dataDict = new Dictionary<string, string>();
            }

            public string getAttribute(string attrib)
            {
                string result;
                if (dataDict.TryGetValue(attrib, out result))
                    return result;
                return string.Empty;
            }
        }

    }
}
