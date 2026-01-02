using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL
{
    public class MdmDbUserCapabilities
    {
        private const string IdhPropertyName = "IDH";
        private const string KlgnPropertyName = "KLGN";
        private const string IdnPropertyName = "IDN";

        private IMdmContext _context;
        private LGNKEY _keyLgn;
        private OPEKEY _keyOpe;
        private bool _isValidUser;

        public MdmDbUserCapabilities(IMdmContext context)
        {
            Initialize(context);
        }

        private void Initialize(IMdmContext context)
        {
            _context = context;

            _keyLgn = TrnModelKey.FromId<LGNKEY>(_context.User.Id, _context.Encryptor);
            _keyOpe = TrnModelKey.FromId<OPEKEY>(_context.User.OperatorId, _context.Encryptor);

            _isValidUser = _keyLgn.IsValid();

            var idnItems = new List<string>();

            _context.User.CompanyIdItems.ForEach(companyId =>
            {
                SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(companyId, _context.Encryptor);
                idnItems.Add(keySinfo.IDN);
            });

            IdnItems = idnItems;
        }

        public bool CanAccessByIdh(string idh)
        {
            bool isAuthorized = _isValidUser && idh == Idh;
            return isAuthorized;
        }

        //TODO [CR] WIP
        //public TrnModelKeyArrayFilter<T> FilterByAllowedIdh<T>(TrnModelKeyArrayFilter<T> key)
        //    where T : ITrnModelKey, new()
        //{
        //    //List<string> idItems=new
        //    //ITrnModelKeyArrayFilter allowedKey=new TrnModelKeyArrayFilter(


        //    if (_isValidUser && key != null)
        //    {
        //        var properties = TrnModelKey.GetProperties<T>();
        //        var piIdh = FindProperty(IdhPropertyName, properties);
        //        isAuthorized = IsAuthorizedProperty(piIdh, key, Idh);
        //    }

        //    return isAuthorized;
        //}

        public bool CanAccessByIdh<T>(T key) where T : ITrnModelKey
        {
            bool isAuthorized = false;

            if (_isValidUser && key != null)
            {
                var properties = TrnModelKey.GetProperties<T>();
                var piIdh = FindProperty(IdhPropertyName, properties);
                isAuthorized = IsAuthorizedProperty(piIdh, key, Idh);
            }

            return isAuthorized;
        }

        public void ThrowIfCannotAccessByIdh(string idh)
        {
            if (!CanAccessByIdh(idh))
                throw new TrnUnauthorizedResourceException(_context.Resources, $"CannotAccessByIdh:{idh} {_context.User.TrySerializeAsJson(TrnJsonSettings.ForLog, _context.Logger)}");
        }

        public TrnStringFilter GetIdhFilter()
        {
            return new TrnStringFilter(Idh);
        }

        //TODO [CR] WIP
        //public ITrnModelKeyArrayFilter FilterByAllowedIdhKlgn(ITrnModelKeyArrayFilter key)
        //{
        //    bool isAuthorized = false;

        //    if (_isValidUser && key != null)
        //    {
        //        var properties = TrnModelKey.GetProperties<T>();
        //        isAuthorized = IsAuthorizedProperty(FindProperty(IdhPropertyName, properties), key, Idh)
        //                        && IsAuthorizedProperty(FindProperty(KlgnPropertyName, properties), key, Klgn);
        //    }

        //    return isAuthorized;
        //}

        public bool CanAccessByIdhKlgn<T>(T key) where T : ITrnModelKey
        {
            bool isAuthorized = false;

            if (_isValidUser && key != null)
            {
                var properties = TrnModelKey.GetProperties<T>();
                isAuthorized = IsAuthorizedProperty(FindProperty(IdhPropertyName, properties), key, Idh)
                                && IsAuthorizedProperty(FindProperty(KlgnPropertyName, properties), key, Klgn);
            }

            return isAuthorized;
        }

        public void ThrowIfCannotAccessByIdhKlgn<T>(T key) where T : ITrnModelKey
        {
            if (!CanAccessByIdhKlgn(key))
                throw new TrnUnauthorizedResourceException(_context.Resources, $"CannotAccessByIdhKlgn:{key?.TrySerializeAsJson(TrnJsonSettings.ForLog, _context.Logger)} {_context.User.TrySerializeAsJson(TrnJsonSettings.ForLog, _context.Logger)}");
        }

        public TrnStringFilter GetKlgnFilter()
        {
            return new TrnStringFilter(Klgn);
        }

        public bool CanAccessByIdn(string idn)
        {
            bool isAuthorized = _isValidUser && IdnItems.Contains(idn);
            return isAuthorized;
        }

        //TODO [CR] WIP
        //public ITrnModelKeyArrayFilter FilterByAllowedIdn(ITrnModelKeyArrayFilter key)
        //{
        //    bool isAuthorized = false;

        //    if (_isValidUser && key != null)
        //    {
        //        var properties = TrnModelKey.GetProperties<T>();
        //        var piIdn = FindProperty(IdnPropertyName, properties);
        //        isAuthorized = piIdn != null && IdnItems.Contains((string)piIdn.GetValue(key));
        //    }

        //    return isAuthorized;
        //}

        public bool CanAccessByIdn<T>(T key) where T : ITrnModelKey
        {
            bool isAuthorized = false;

            if (_isValidUser && key != null)
            {
                var properties = TrnModelKey.GetProperties<T>();
                var piIdn = FindProperty(IdnPropertyName, properties);
                isAuthorized = piIdn != null && IdnItems.Contains((string)piIdn.GetValue(key));
            }

            return isAuthorized;
        }

        public void ThrowIfCannotAccessByIdn(string idn)
        {
            if (!CanAccessByIdn(idn))
                throw new TrnUnauthorizedResourceException(_context.Resources, $"CannotAccessByIdn:{idn} {_context.User.TrySerializeAsJson(TrnJsonSettings.ForLog, _context.Logger)}");
        }

        public TrnStringArrayFilter GetIdnItemsFilter()
        {
            return new TrnStringArrayFilter(IdnItems.ToArray());
        }

        private static bool IsAuthorizedProperty(PropertyInfo pi, ITrnModelKey key, string value)
        {
            bool isAuthorized = pi == null || (string)pi.GetValue(key) == value;
            return isAuthorized;
        }

        private static PropertyInfo FindProperty(string propertyName, List<PropertyInfo> properties)
        {
            var pi = properties.FirstOrDefault(x => x.Name.ToUpperInvariant() == propertyName.ToUpperInvariant());
            return pi;
        }

        public string Idh => _keyLgn.IDH;

        public string Klgn => _keyLgn.KLGN;

        public string KAuth => _context.User.OperatorCode;

        public IEnumerable<string> IdnItems { get; private set; }

        public string OperatorIdn => _keyOpe.IDN;

        public string Kop => _keyOpe.KOP;

        public MdmEnvironmentKind Environment => _context.User.ClientEnvironmentParams.Environment;

        public IEnumerable<MdmServiceKind> Services => _context.User.ClientEnvironmentParams.Services;
    }
}