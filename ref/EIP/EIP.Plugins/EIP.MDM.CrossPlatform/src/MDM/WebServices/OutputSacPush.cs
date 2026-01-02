//using System;
//using System.Collections.Generic;
//using System.Runtime.Serialization;
//using Terranova.EIP.Model.WebService;

//namespace Terranova.EIP.Plugin.MDM.WebServices
//{
//    [DataContract]
//    public class OutputSacPush : ResultBase
//    {
//        public void ChangeResult(Exception ex)
//        {
//            ChangeResult<CauseType>(false, CauseType.ErrorFatalUnexpected, ex.Message.RemoveSensitiveData());
//        }

//        [DataMember()]
//        public List<Guid> ListErrorID { get; set; }

//        [DataMember()]
//        public bool Result { get; set; }
//    }
//}