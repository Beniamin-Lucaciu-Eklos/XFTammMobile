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

namespace ICube.XmlPdu.Infra
{
    /// <summary>
    /// Xml PDU Exception
    /// </summary>
    public class XmlPduException : Exception
    {
        /// <summary>
        /// Xml PDU Exception Constructor
        /// </summary>
        /// <param name="msg"></param>
        public XmlPduException(String msg)
            : base("XmlPdu." + msg)
        {
        }
    }
}
