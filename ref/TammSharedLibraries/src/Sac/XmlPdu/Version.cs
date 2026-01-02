//**********************************************************************
//  DLMS/COSEM components
//
//  i-cube, 1376 Goumoens-la-Ville, Switzerland
//          infos@icube.ch
//
// (C)Copyright 2004-2010
//**********************************************************************

using System;
using System.Collections.Generic;
using System.Text;

using System.Reflection;
namespace ICube.XmlPdu
{
    /// <summary>
    /// EzHdlc version.
    /// </summary>
    public static class Version
    {
        /// <summary>
        /// Gets EzHdlc version string.
        /// </summary>
        /// <returns></returns>
        public static string VersionStr
        {
            get
            {
                // Get the version of the current application.
                Assembly _assembly = Assembly.GetExecutingAssembly();
                AssemblyName _assemblyName = _assembly.GetName();
                System.Version _assemblyVersion = _assemblyName.Version;
                string _version;
#if(!TRIAL)
                _version = string.Format("{0}, Version {1}", _assemblyName.Name, _assemblyVersion.ToString());
#else
                _version = string.Format("{0}, Trial Version {1}", _assemblyName.Name, _assemblyVersion.ToString());
#endif
#if(DEBUG)
                _version += " - Debug";
#endif
                return _version;
            }
        }
    }
}
