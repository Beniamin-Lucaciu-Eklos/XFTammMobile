using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Users;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwFeatures;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users
{
    public static class UserV1MappingHelper
    {
        public class UserSwFeaturesInfo
        {
            public TrnApplicationKind? ApplicationKind { get; set; }
            public TrnSwFeatureKind? FeatureKind { get; set; }
            public string DefaultDescription { get; set; }
        }

        private static readonly Dictionary<string, UserSwFeaturesInfo> UserSwFeaturesInfoMap = new Dictionary<string, UserSwFeaturesInfo>()
        {
            { MdmConstants.AccountPermissionExtendedCode, new UserSwFeaturesInfo{ ApplicationKind= TrnApplicationKind.Web,FeatureKind= TrnSwFeatureKind.Editing, DefaultDescription = "Editing: Profilazione"  } },
            { MdmConstants.TrnPermissionExtendedCode, new UserSwFeaturesInfo{ ApplicationKind= TrnApplicationKind.Web,FeatureKind= TrnSwFeatureKind.Hidden , DefaultDescription = "Autorizzazione speciale Terranova" } },
        };

        public static UserSwFeaturesInfo GetUserSwFeatureInfo(string code)
        {
            var info = UserSwFeaturesInfoMap.ContainsKey(code) ? UserSwFeaturesInfoMap[code] : new UserSwFeaturesInfo();
            return info;
        }

        public static object CompanyProfileReducedV1MappingHelper { get; private set; }

        public static string LCPERSeparator = "$";

        public static IMdmUser MapMdmUser(UserV1 user, string token, ITrnContext context)
        {
            LGNKEY keyLgn = LGNKEY.FromId<LGNKEY>(user.Id, context.Encryptor);

            var item = new MdmUser()
            {
                OperatorCode = keyLgn.KAUTH,
                Token = token,
                Id = user.Id,
                Name = user.UserName,
                Email = user.Email,
                LanguageTag = user.Language.IfNull(() => TrnLanguage.EN).ToLanguageTag(),
                IsAdmin = user.IsAdmin,
            };

            return item;
        }

        public static LGN MapUserV1(UserV1 userV1, ITrnContext context)
        {
            LGNKEY keyLgn = LGNKEY.FromId<LGNKEY>(userV1.Id, context.Encryptor);

            return new LGN()
            {
                IDH = keyLgn.IDH,
                KLGN = keyLgn.KLGN,
                KAUTH = keyLgn.KAUTH,
                NOM = userV1.FirstName,
                COG = userV1.LastName,
                EML = userV1.Email,
                USN = userV1.UserName,
                FST = userV1.Status.IfNull(() => TrnUserStatus.Disabled),
                LNG = userV1.Language.IfNull(() => TrnLanguage.EN),
                DTLA = userV1.LastAccessDate,
                LCPER = !userV1.IsAdmin ? BuildLCPER(userV1.SwFeatures) : BuildLCPERForAdmin(),
            };
        }

        public static InternalUserV1 MapUserV1(LGN lgn, ITrnContext context)
        {
            var user = new InternalUserV1();

            MapUserV1(user, lgn, context);

            return user;
        }

        public static void MapUserV1(InternalUserV1 user, LGN lgn, ITrnContext context)
        {
            user.Id = lgn.GetId(context.Encryptor);
            user.UserName = lgn.USN;
            user.FirstName = lgn.NOM;
            user.LastName = lgn.COG;
            user.Email = lgn.EML;
            user.Language = lgn.LNG.Wrap(context);
            user.LastAccessDate = lgn.DTLA;
            user.Status = lgn.FST.Wrap(context);
            user.InternalId = lgn.KAUTH;
            user.SwFeatures = MapLCPER(lgn.LCPER, context);
            user.HasAdminPermission = user.IsAdmin = HasAdminAdminPermission(lgn);
        }

        public static InternalUserV1 MapUserV1(LGNEx lgnEx, ITrnContext context)
        {
            var user = new InternalUserV1();

            SINFOCEx sinfocEx = new SINFOCEx()
            {
                IDH = lgnEx.IDH,
                DHIE = lgnEx.DHIE,
                TYCO = lgnEx.TYCO,
                NCOMP = lgnEx.NCOMP,
            };

            MapUserV1(user, lgnEx, context);

            user.CompanyProfile = CompanyProfileV1MappingHelper.MapCompanyProfileReducedV1(sinfocEx, context);

            return user;
        }

        public static InternalUserV1 MapUserV1(LGN lgn, CompanyProfileReducedV1 company, ITrnContext context)
        {
            var user = new InternalUserV1();

            MapUserV1(user, lgn, context);

            user.CompanyProfile = company;

            return user;
        }

        public static LoggedUserV1 MapLoggedUserV1(LGNEx lgnEx, ITrnContext context)
        {
            LoggedUserV1 item = new LoggedUserV1(MapUserV1(lgnEx, context));
            return item;
        }

        public static LGN MapLoggedUserV1(LoggedUserV1 user, ITrnContext context)
        {
            return MapUserV1(user, context);
        }

        public static string BuildLCPER(List<SwFeatureV1> swFeatures)
        {
            string lcper = null;

            if (swFeatures?.Count() > 0)
            {
                lcper = swFeatures.Select(x => x.Code).SafeJoinNoNulls(LCPERSeparator);
            }

            return lcper;
        }

        public static string BuildLCPERForAdmin()
        {
            return MdmConstants.AdminPermissionExtendedCode;
        }

        public static List<SwFeatureV1> MapLCPER(string lcper, ITrnContext context)
        {
            List<SwFeatureV1> swFeatures = null;

            if (!lcper.IsNullOrWhiteSpace())
            {
                swFeatures = lcper.SafeSplit(LCPERSeparator)?.Select(x => MapUserSwFeatureCode(x, context))?.ToList();
            }

            return swFeatures ?? new List<SwFeatureV1>();
        }

        public static SwFeatureV1 MapUserSwFeatureCode(string code, ITrnContext context)
        {
            var feature = GetUserSwFeatureInfo(code);
            return new SwFeatureV1()
            {
                Code = code,
                Application = feature?.ApplicationKind.Wrap(context),
                Kind = feature?.FeatureKind.Wrap(context),
                Description = code.GetSwFeatureResource(feature?.DefaultDescription, context),
            };
        }

        public static string GetSwFeatureResource(this string code, string defaultDescription, ITrnContext context)
        {
            return SwFeatureV1MappingHelper.MapDescription(code, defaultDescription, context);
        }

        public static bool HasAdminAdminPermission(LGN lgn)
        {
            return lgn?.LCPER?.Contains(MdmConstants.AdminPermissionExtendedCode) ?? false;
        }
    }
}