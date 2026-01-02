using SharedDataStore;
using System.Collections.Generic;
using System.Linq;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsDataManagerHelper
    {
        #region Unit Converters

        /// <summary>
        /// Classe contenente metodi di conversione per unità di misura specifiche.
        /// </summary>
        public static class UnityConverterHelper
        {
            /// <summary>
            /// Converte un valore in gradi Celsius in Kelvin.
            /// </summary>
            /// <param name="value">Valore in Celsius</param>
            public static double? KelvinUnitConverter(double? value)
            {
                return value + 273.15;
            }
        }

        #endregion Unit Converters


        #region Estrazione Dbase automatica

        public delegate double? UnityConverterDelegate(double? value);

        //TODO la classe seguente potrebbe incorporare metodi per la restituzione di MeasureDescriptor(s) mantenendo private le sue proprietà
        public class CapturedEntityDescriptor
        {
            /// <summary>
            /// Represents a delegate used to convert Unity-specific objects or data.
            /// </summary>
            /// <remarks>This delegate is intended for scenarios where Unity-related conversions are
            /// required. The specific conversion logic is defined by the method assigned to this delegate.</remarks>
            public UnityConverterDelegate UnityConverter;       //default value is null

            /// <summary>
            /// Represents the true output type of the measurement or value.
            /// </summary>
            public OutType Grandezza;

            /// <summary>
            /// Represents the output type used for insertion into TraceMeasures.
            /// </summary>
            public OutType GrandezzaTM;

            /// <summary>
            /// Represents the DLMS data type associated with the current instance.
            /// </summary>
            public DlmsDataType DataType;

            /// <summary>
            /// Represents the fascia value associated with the object.
            /// </summary>
            public int Fascia;                          //default value is 0

            /// <summary>
            /// Represents the structure of a DLMS profile element.
            /// </summary>
            public DlmsProfileElement StructureDlmsProfileElement;  //TODO Questo è un elemento estraneo, controllare che non sia opportuna un'altra classe

            /// <summary>
            /// Potenza di scala per il valore della grandezza.
            /// </summary>
            public sbyte Scaler { get; set; }           //default value is 0



            #region Costruttori usato solo con il DLMS/XML, da rimuovere quando useremo solo il Wrapper

            public CapturedEntityDescriptor(OutType grandezza, OutType grandezzaTM, int fascia, DlmsDataType dataType, UnityConverterDelegate unityConverter)
            {
                Grandezza = grandezza;
                GrandezzaTM = grandezzaTM;
                DataType = dataType;
                UnityConverter = unityConverter;
                Fascia = fascia;
            }

            public CapturedEntityDescriptor(OutType grandezza, OutType grandezzaTM, DlmsDataType dataType, UnityConverterDelegate converterDelegate)
                : this(grandezza, grandezzaTM, 0, dataType, converterDelegate)
            { }

            #endregion

            public CapturedEntityDescriptor(DlmsProfileElement StructDescription, OutType Grandezza, OutType GrandezzaTM, DlmsDataType DataType)
            {
                this.StructureDlmsProfileElement = StructDescription;
                this.Grandezza = Grandezza;
                this.GrandezzaTM = GrandezzaTM;
                this.DataType = DataType;
            }





            /// <summary>
            /// Initializes a new instance of the <see cref="CapturedEntityDescriptor"/> class with the specified
            /// parameters.
            /// </summary>
            /// <param name="Grandezza">The primary output type associated with the entity.</param>
            /// <param name="GrandezzaTM">The secondary output type associated with the entity.</param>
            /// <param name="DataType">The DLMS data type that defines the format of the entity's data.</param>
            /// <param name="scaler">An optional scaling factor applied to the entity's data. Defaults to 0.</param>
            /// <param name="converterDelegate">An optional delegate used to convert the entity's data to a different unity of measure. Can be
            /// <see langword="null"/>.</param>
            public CapturedEntityDescriptor(OutType grandezza, OutType grandezzaTM, DlmsDataType dataType, sbyte scaler = 0, UnityConverterDelegate converterDelegate = null)
                : this(grandezza, grandezzaTM, 0, dataType, scaler, converterDelegate)
            { }

            public CapturedEntityDescriptor(OutType grandezza, OutType grandezzaTM, int fascia, DlmsDataType dataType, sbyte scaler = 0, UnityConverterDelegate converterDelegate = null)
            {
                Grandezza = grandezza;
                GrandezzaTM = grandezzaTM;
                DataType = dataType;
                Scaler = scaler;
                UnityConverter = converterDelegate;
                Fascia = fascia;
            }


            /// <summary>
            /// Scales the given value using the specified scaler and converts it using the provided unit converter.
            /// </summary>
            /// <remarks>This method applies a scaling operation followed by a unit conversion to the
            /// input value. If either operation fails, the method returns a default value of 0.0.</remarks>
            /// <param name="entity">The descriptor containing the scaler and unit converter to apply.</param>
            /// <param name="value">The value to be scaled and converted.</param>
            /// <returns>The scaled and converted value as a <see langword="double"/>.  Returns 0.0 if the scaling or conversion
            /// fails.</returns>
            public double ScaleAndConvert(double value)
            {
                try
                {
                    double? Value = Scale(value);
                    Value = Convert(Value);

                    return Value ?? 0.0;
                }
                catch (System.Exception)
                {
                    return 0.0; // In caso di errore, ritorna 0.0 come valore di default
                }
            }

            /// <summary>
            /// Converts the specified value using the provided conversion delegate.
            /// </summary>
            /// <param name="value">The nullable double value to be converted. If <paramref name="value"/> is null, the delegate will not be
            /// invoked.</param>
            /// <param name="unityConverter">A delegate that defines the conversion logic. If null, the method returns the original <paramref
            /// name="value"/>.</param>
            /// <returns>The converted value if <paramref name="unityConverter"/> is provided; otherwise, the original <paramref
            /// name="value"/>.</returns>
            private double? Convert(double? value)
            {
                return (UnityConverter?.Invoke(value)) ?? value;
            }

            /// <summary>
            /// Scales the specified number by a power of ten based on the given scaler.
            /// </summary>
            /// <param name="x">The number to be scaled. Can be <see langword="null"/>.</param>
            /// <param name="scaler">The power of ten by which to scale the number. A value of 0 returns the original number.</param>
            /// <returns>The scaled number, or <see langword="null"/> if <paramref name="x"/> is <see langword="null"/>.</returns>
            private double? Scale(double? x)
            {
                if (Scaler != 0)
                    return x * System.Math.Pow(10, Scaler);
                else
                    return x;
            }
        }

        #endregion


        public class DlmsProfileElement
        {
            public DataHelper.Period Periodo { get; protected set; }
            public CapturedEntityDescriptor[] CapturedEntity { get; protected set; }
            public DlmsObjectId Obis { get; protected set; }
            public DlmsProfileElement(DataHelper.Period periodo, DlmsObjectId objId, CapturedEntityDescriptor[] tipiParametro)
            {
                this.Periodo = periodo;
                this.Obis = objId;
                this.CapturedEntity = tipiParametro;
            }
        }

        public class DlmsDBasess
        {
            private List<DlmsProfileElement> dlmsProfiles = new List<DlmsProfileElement>();

            public DlmsProfileElement GetProfileInfo(DlmsObjectId objId)
            {
                return dlmsProfiles.SingleOrDefault(p => p.Obis == objId);
            }

            public void Add(DlmsProfileElement elemento)
            {
                dlmsProfiles.Add(elemento);
            }

            public DlmsProfileElement[] GetPeriodicProfiles(DataHelper.Period period)
            {
                return dlmsProfiles.Where(x => x.Periodo == period).ToArray();
            }

            public IEnumerator<DlmsProfileElement> GetEnumerator()
            {
                return dlmsProfiles.GetEnumerator();
            }
        }
    }
}
