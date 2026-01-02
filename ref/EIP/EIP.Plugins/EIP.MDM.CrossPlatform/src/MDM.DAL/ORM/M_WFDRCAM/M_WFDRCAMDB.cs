using DBEnum;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFDRCAM
{
    public static class M_WFDRCAMDB
    {
        public static List<M_WFDRCAMEx> Search(
                                            TrnModelKeyArrayFilter<M_WFDRCAMKEY> keyWfdr,
                                            TrnModelKeyArrayFilter<SINFOKEY> keySinfo,
                                            TrnEnumFilter<MdmServiceKind> service,
                                            TrnStringFilter externalId,
                                            TrnStringFilter externalCode,
                                            TrnDateTimeFilter creationDate,
                                            TrnDateTimeFilter dueDate,
                                            TrnEnumArrayFilter<MdmMassiveWorkForceDataReadingOrderStatus> status,
                                            TrnDateTimeFilter workForceExecutionDate,
                                            TrnStringFilter workForceOperatorId,
                                            TrnStringFilter requestOperatorNote,
                                            TrnStringFilter workForceOperatorNote,
                                            int maxItems, ITrnUnitOfWork uow)

        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@" select M_WFDRCAM.*, ROPE.USN R_OPE_USN, ROPE.DOP R_OPE_DOP, WOPE.USN W_OPE_USN, WOPE.DOP W_OPE_DOP, SINFO.DNE1
                                    from M_WFDRCAM
                                    left join OPE ROPE on ROPE.IDN=M_WFDRCAM.IDN and ROPE.KOP=M_WFDRCAM.KOPR
                                    left join OPE WOPE on WOPE.IDN=M_WFDRCAM.IDN and WOPE.KOP=M_WFDRCAM.KOPW
                                    left join SINFO on SINFO.IDN = M_WFDRCAM.IDN
		                            where 1=1");

                qb.AddFilterClause(keyWfdr, "M_WFDRCAM");
                qb.AddFilterClause(service, "M_WFDRCAM.KS");
                qb.AddFilterClause(externalId, "M_WFDRCAM.EXTID");
                qb.AddFilterClause(externalCode, "M_WFDRCAM.EXTCODE");
                qb.AddFilterClause(creationDate, StringDateMode.yyyyMMddHHmmss, "M_WFDRCAM.UCD");
                qb.AddFilterClause(dueDate, StringDateMode.yyyyMMddHHmmss, "M_WFDRCAM.DTE");
                qb.AddFilterClause(status, "M_WFDRCAM.FST");
                qb.AddFilterClause(workForceExecutionDate, StringDateMode.yyyyMMddHHmmss, "M_WFDRCAM.UPD");

                if (workForceOperatorId.IsApplicable())
                {
                    var opeKeyForKOPW = TrnModelKey.FromId<OPEKEY>(workForceOperatorId.Value, uow.Context.Encryptor);
                    string coupleQuery = $"(M_WFDRCAM.IDN={opeKeyForKOPW.IDN.GetParamValue()} and M_WFDRCAM.KOPR ={opeKeyForKOPW.KOP.GetParamValue()})";
                    qb.Append($" and {coupleQuery}");
                }

                qb.AddFilterClause(requestOperatorNote, "M_WFDRCAM.NTER");
                qb.AddFilterClause(workForceOperatorNote, "M_WFDRCAM.NTEW");

                if (!keyWfdr.IsApplicable())
                    qb.AddFilterClause(keySinfo, "M_WFDRCAM");

                qb.ApplyTopClause(maxItems);

                List<M_WFDRCAMEx> items = qb.Search<M_WFDRCAMEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_WFOEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static M_WFDRCAMEx Load(M_WFDRCAMKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append($@" select M_WFDRCAM.*, OPER.USN R_OPE_USN, OPER.DOP R_OPE_DOP, OPEW.USN W_OPE_USN, OPEW.DOP W_OPE_DOP, SINFO.DNE1 SINFO_DNE1
                    from M_WFDRCAM
                    inner join OPE OPER on OPER.IDN = M_WFDRCAM.IDN and OPER.KOP = M_WFDRCAM.KOPR
                    inner join OPE OPEW on OPEW.IDN = M_WFDRCAM.IDN and OPEW.KOP = M_WFDRCAM.KOPW
                    inner join SINFO on SINFO.IDN = M_WFDRCAM.IDN                    
                    where M_WFDRCAM.IDN = @IDN and KWFDR = @KWFDR");

                qb.AddParam("IDN", key.IDN);
                qb.AddParam("KWFDR", key.KWFDR);

                return qb.Load<M_WFDRCAMEx>();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_WFDRCAM>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static M_WFDRCAMEx Create(M_WFDRCAMEx item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (item.KWFDR.IsNullOrEmpty())
                {
                    qb = uow.CreateQueryBuilder();

                    item.KWFDR = qb.NewId(x => x.Idn(item.IDN).Sequence("M_WFDRCAM").Size(6));
                }

                Normalize(item);

                qb = uow.CreateQueryBuilder();

                qb.Append(@"insert into M_WFDRCAM (IDN, KWFDR, FST, KS, EXTID, EXTCODE, EXMD, SRC, KOPR, KOPW, DTE, DTA, DTDS, DTDE, DTORS, DTORE, DTF, NTER, NTEW, NPI, NFSTO, NFSTK, DAT, TSHD, UCD, UPS, UPD) values (@IDN, @KWFDR, @FST, @KS, @EXTID, @EXTCODE, @EXMD, @SRC, @KOPR, @KOPW, @DTE, @DTA, @DTDS, @DTDE, @DTORS, @DTORE, @DTF, @NTER, @NTEW, @NPI, @NFSTO, @NFSTK, @DAT, @TSHD, @UCD, @UPS, @UPD)");

                qb.AddParams(item);
                qb.Execute();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, item);
                throw;
            }
        }

        public static M_WFDRCAMEx Update(M_WFDRCAMEx item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                Normalize(item);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update M_WFDRCAM set IDN=@IDN, KWFDR=@KWFDR, FST=@FST, EXTID=@EXTID, EXTCODE=@EXTCODE,
                            EXMD=@EXMD, SRC=@SRC, KOPR=@KOPR, KOPW=@KOPW, DTE=@DTE, DTA=@DTA, DTDS=@DTDS, DTDE=@DTDE,
                            DTORS=@DTORS, DTORE=@DTORE, DTF=@DTF, NTER=@NTER, NTEW=@NTEW, NPI=@NPI, NFSTO=@NFSTO, NFSTK=@NFSTK, DAT=@DAT, TSHD=@TSHD,
                            UCD=@UCD, UPS=@UPS, UPD=@UPD where IDN = {item.IDN.GetParamValue()} and KWFDR = {item.KWFDR.GetParamValue()} ");

                qb.AddParams(item);

                int affectedRowsCount = qb.Execute();

                if (affectedRowsCount != 1) return null;

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb, item);
                throw;
            }
        }

        private static void Normalize(M_WFDRCAM item)
        {
            item.UPS = NormalizeUpsValue(item.UPS);

            item.UCD = DateTime.Now;

            item.UPD = NormalizeUpdValue(item.UPD);

            item.NTER = NormalizeNoteValue(item.NTER);

            item.NTEW = NormalizeNoteValue(item.NTEW);

            item.EXTID = $"{item.IDN}{item.KWFDR}";
        }

        private static string NormalizeNoteValue(string note)
        {
            if (!note.IsNullOrWhiteSpace() && note.Length > 255)
                note = note.Substring(0, 252) + "...";

            return note;
        }

        private static string NormalizeUpsValue(string ups)
        {
            if (ups.IsNullOrWhiteSpace())
                ups = MdmConstants.MdmOperatorDescription;

            if (ups.Length > 16)
                ups = ups.Substring(0, 16);

            return ups;
        }

        private static DateTime NormalizeUpdValue(DateTime? upd)
        {
            return upd.HasValue ? upd.Value : DateTime.Now;
        }

        public static List<M_WFDRCAMEx> MassiveWorkForceDataReadingOrderAssigned(OPEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    select M_WFDRCAM.*, OPER.USN R_OPE_USN, OPER.DOP R_OPE_DOP, OPEW.USN W_OPE_USN, OPEW.DOP W_OPE_DOP, SINFO.DNE1 SINFO_DNE1
                    from M_WFDRCAM
                    inner join OPE OPER on OPER.IDN = M_WFDRCAM.IDN and OPER.KOP = M_WFDRCAM.KOPR
                    inner join OPE OPEW on OPEW.IDN = M_WFDRCAM.IDN and OPEW.KOP = M_WFDRCAM.KOPW
                    inner join SINFO on SINFO.IDN = M_WFDRCAM.IDN
                    where M_WFDRCAM.FST = @FST and M_WFDRCAM.KOPW = @KOPW and M_WFDRCAM.IDN = @IDN");

                qb.AddParam("FST", MdmMassiveWorkForceDataReadingOrderStatus.Assigned.GetDBValue());
                qb.AddParam("KOPW", key.KOP);
                qb.AddParam("IDN", key.IDN);
                              
                return qb.Search<M_WFDRCAMEx>();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_WFDRCAM>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static List<M_WFDRCAMEx> MassiveWorkForceDataReadingReadyToBeFinalize(int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append($@"
                    select  M_WFDRCAM.*, OPER.USN R_OPE_USN, OPER.DOP R_OPE_DOP, OPEW.USN W_OPE_USN, OPEW.DOP W_OPE_DOP, SINFO.DNE1 SINFO_DNE1 from M_WFDRCAM 
                     inner join OPE OPER on OPER.IDN = M_WFDRCAM.IDN and OPER.KOP = M_WFDRCAM.KOPR
                    inner join OPE OPEW on OPEW.IDN = M_WFDRCAM.IDN and OPEW.KOP = M_WFDRCAM.KOPW
                    inner join SINFO on SINFO.IDN = M_WFDRCAM.IDN
                    where M_WFDRCAM.FST in (@FSTR, @FSTC)
                ");
                qb.AddParam("FSTR", MdmMassiveWorkForceDataReadingOrderStatus.OutcomeReceived.GetDBValue());
                qb.AddParam("FSTC", MdmMassiveWorkForceDataReadingOrderStatus.CancelingRequested.GetDBValue());
                qb.ApplyTopClause(maxItems);

                return qb.Search<M_WFDRCAMEx>();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_WFDRCAM>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static List<M_WFDRCAMEx> MassiveWorkForceDataReadingInProgress(int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append($@"
                    select  M_WFDRCAM.*, OPER.USN R_OPE_USN, OPER.DOP R_OPE_DOP, OPEW.USN W_OPE_USN, OPEW.DOP W_OPE_DOP, SINFO.DNE1 SINFO_DNE1 from M_WFDRCAM 
                     inner join OPE OPER on OPER.IDN = M_WFDRCAM.IDN and OPER.KOP = M_WFDRCAM.KOPR
                    inner join OPE OPEW on OPEW.IDN = M_WFDRCAM.IDN and OPEW.KOP = M_WFDRCAM.KOPW
                    inner join SINFO on SINFO.IDN = M_WFDRCAM.IDN
                    where M_WFDRCAM.FST in (@FSTR, @FSTD)
                ");
                qb.AddParam("FSTR", MdmMassiveWorkForceDataReadingOrderStatus.ReceivingOutcome.GetDBValue());
                qb.AddParam("FSTD", MdmMassiveWorkForceDataReadingOrderStatus.DownloadedOnHandheld.GetDBValue());
                qb.ApplyTopClause(maxItems);

                return qb.Search<M_WFDRCAMEx>();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_WFDRCAM>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UpdateStatisticMassiveWorkForceDataReading(M_WFDRCAMKEY mwc, int NFSTO, int NFSTK, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append($@"update M_WFDRCAM set NFSTO = @NFSTO, NFSTK = @NFSTK
                          where IDN = @IDN and KWFDR = @KWFDR");
                qb.AddParam("IDN", mwc.IDN);
                qb.AddParam("KWFDR", mwc.KWFDR);
                qb.AddParam("NFSTO", NFSTO);
                qb.AddParam("NFSTK", NFSTK);
                return qb.Execute();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }


        public static M_WFDRCAM FinalizeMassiveWorkForceDataReading(M_WFDRCAM mwc, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                mwc.UPS = NormalizeUpsValue(mwc.UPS);

                qb = uow.CreateQueryBuilder();
                qb.Append($@"update M_WFDRCAM set DTF = @Now, NFSTO = @NFSTO, NFSTK = @NFSTK, NPI = @NPI, UPS = @UPS, UPD = @Now, FST = @FST
                          where IDN = @IDN and KWFDR = @KWFDR");

                qb.AddParam("IDN", mwc.IDN);
                qb.AddParam("KWFDR", mwc.KWFDR);
                qb.AddParam("Now", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("NFSTO", mwc.NFSTO);
                qb.AddParam("NFSTK", mwc.NFSTK);
                qb.AddParam("NPI", mwc.NPI);
                qb.AddParam("FST", mwc.FST);
                qb.AddParam("UPS", mwc.UPS);

                var affectedRowsCount = qb.Execute();

                return Load(mwc, uow);
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int ChangeStatus(M_WFDRCAM_StatusChange item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                item.UPS = NormalizeUpsValue(item.UPS);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update M_WFDRCAM set UPS = @UPS, UPD = @UPD, FST = @FSTN, NTEW = @NTEW");

                qb.AddParam("UPD", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("UPS", item.UPS);
                qb.AddParam("IDN", item.IDN);
                qb.AddParam("KWFDR", item.KWFDR);
                qb.AddParam("FSTC", item.FST_Current.GetDbValue());
                qb.AddParam("FSTN", item.FST_New.GetDbValue());
                qb.AddParam("NTEW", item.NTEW);
               
                if (item.DTDE.HasValue)
                {
                    qb.Append($@" , DTDE = @DTDE ");
                    qb.AddParam("DTDE", item.DTDE.Value, StringDateMode.yyyyMMddHHmmss);
                }
                if (item.DTDS.HasValue)
                {
                    qb.Append($@" , DTDS = @DTDS ");
                    qb.AddParam("DTDS", item.DTDS.Value, StringDateMode.yyyyMMddHHmmss);
                }
                if (item.DTORE.HasValue)
                {
                    qb.Append($@" , DTORE = @DTORE ");
                    qb.AddParam("DTORE", item.DTORE.Value, StringDateMode.yyyyMMddHHmmss);
                }
                if (item.DTORS.HasValue)
                {
                    qb.Append($@" , DTORS = @DTORS ");
                    qb.AddParam("DTORS", item.DTORS.Value, StringDateMode.yyyyMMddHHmmss);
                }
                if (item.DTF.HasValue)
                {
                    qb.Append($@" , DTF = @DTF ");
                    qb.AddParam("DTF", item.DTF.Value, StringDateMode.yyyyMMddHHmmss);
                }
                if (item.DTA.HasValue)
                {
                    qb.Append($@" , DTA = @DTA ");
                    qb.AddParam("DTA", item.DTA.Value, StringDateMode.yyyyMMddHHmmss);
                }

                if (item.NPI.HasValue)
                {
                    qb.Append($@" , NPI = @NPI ");
                    qb.AddParam("NPI", item.NPI);
                }

                qb.Append($@" where IDN = @IDN and KWFDR = @KWFDR and FST = @FSTC");

                return qb.Execute();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }
    }
}