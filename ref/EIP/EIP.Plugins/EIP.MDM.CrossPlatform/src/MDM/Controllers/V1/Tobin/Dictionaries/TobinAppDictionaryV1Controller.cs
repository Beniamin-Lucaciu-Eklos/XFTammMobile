using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Tobin;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Tobin.Dictionaries
{
    /// <summary>
    /// AppDictionariesController
    /// </summary>
    [SwaggerTag("TobinAppDictionaryV1", AddToDocument = true, Description = "Tobin dictionaries")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "tobin/dictionaries", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class TobinAppDictionaryV1Controller : MdmUnauthorizedController<IMdmUnitOfWork>
    {
        public TobinAppDictionaryV1Controller()
            : this(null)
        {
        }

        public TobinAppDictionaryV1Controller(IMdmUnitOfWork uow)
             : base(uow)
        {
        }

        public override IMdmUnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetMdmV1UnitOfWork(context);
        }

        /// <summary>
        /// Search for an app dictionary
        /// </summary>
        /// <param name="code">Dictionary code</param>
        /// <returns>List with a single <see cref="AppDictionaryV1"/></returns>
        [Route("{code}")]
        [HttpGet()]
        [SwaggerResponse(typeof(List<AppDictionaryV1>))]
        public IHttpActionResult SearchbyCode(string code)
        {
            return SearchDictionaries(code);
        }

        /// <summary>
        /// Search app dictionaries
        /// </summary>
        /// <returns>List of <see cref="AppDictionaryV1"/></returns>
        [Route()]
        [HttpGet()]
        [SwaggerResponse(typeof(List<AppDictionaryV1>))]
        public IHttpActionResult Search()
        {
            return SearchDictionaries(null);
        }

        private IHttpActionResult SearchDictionaries(string code)
        {
            var appDictionaries = new List<AppDictionaryV1>();            

            try
            {
                TrnLanguage language = (ControllerContext.Request.Headers.AcceptLanguage.FirstOrDefault()?.Value).ToTrnLanguageOrDefault();

                appDictionaries = UnitOfWork.Framework.SearchAppDictionariesForSuggestionEngine(language, code);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalServerError(ex);
            }

            return Content(System.Net.HttpStatusCode.OK, appDictionaries);
        }
    }
}
