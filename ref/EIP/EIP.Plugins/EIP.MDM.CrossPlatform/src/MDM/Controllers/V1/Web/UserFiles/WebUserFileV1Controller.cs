using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net.Http;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.UserFiles;
using Terranova.WebApi.Data;
using Terranova.WebApi.IO;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.UserFiles
{
    [SwaggerTag("WebUserFileV1", AddToDocument = true, Description = "Uploading/Downloading files to server")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/userfiles", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebUserFileV1Controller : MdmAuthorizedController<IUserFileV1UnitOfWork>
    {
        public WebUserFileV1Controller()
            : this(null)
        {
        }

        public WebUserFileV1Controller(IUserFileV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IUserFileV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetUserFileV1UnitOfWork(context);
        }

        /// <summary>
        /// Download a file from server
        /// </summary>
        /// <version>1</version>
        /// <param name="id">File Id</param>
        /// <returns>File content (as a byte array)</returns>
        [Route("{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<UserFileV1>))]
        public TrnWebApiFileResult<UserFileV1> Download(string id)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.UserFileV1Service.DownloadForApi(id);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Download a file template from server
        /// </summary>
        /// <version>1</version>
        /// <param name="code">File code</param>
        /// <param name="format">File format</param>
        /// <returns>UserFileV1</returns>
        [Route("templates/{code}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<UserFileV1>))]
        public TrnWebApiFileResult<UserFileV1> DownloadTemplate(string code, [FromUri] TrnWebApiFileKind format)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.UserFileV1Service.DownloadTemplateForApi(code, format);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Download a file guide from server
        /// </summary>
        /// <version>1</version>
        /// <param name="code">File code</param>
        /// <returns>UserFileV1</returns>
        [Route("templates/{code}/guide")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<UserFileV1>))]
        public TrnWebApiFileResult<UserFileV1> DownloadTemplateGuide(string code)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.UserFileV1Service.DownloadGuideForApi(code);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Upload files to server
        /// </summary>
        /// <version>1</version>
        /// <returns>The uploaded list of <see cref="UploadedUserFileInfoV1"/></returns>
        [Route()]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<UploadedUserFileInfoV1>>))]
        public TrnWebApiResult Upload()
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var attachments = new Dictionary<string, byte[]>();

                    //var requestContent = (HttpContent)new StreamContent((Request.Properties["MS_OwinContext"] as Microsoft.Owin.OwinContext).Request.Body);
                    //var multipartProvider = new MultipartMemoryStreamProvider();
                    //var items = requestContent.ReadAsMultipartAsync(multipartProvider).Result;

                    Stream reqStream = Request.Content.ReadAsStreamAsync().Result;
                    MemoryStream tempStream = new MemoryStream();
                    reqStream.CopyTo(tempStream);

                    tempStream.Seek(0, SeekOrigin.End);
                    StreamWriter writer = new StreamWriter(tempStream);
                    writer.WriteLine();
                    writer.Flush();
                    tempStream.Position = 0;

                    StreamContent streamContent = new StreamContent(tempStream);
                    foreach (var header in Request.Content.Headers)
                    {
                        streamContent.Headers.Add(header.Key, header.Value);
                    }

                    var multipartProvider = new MultipartMemoryStreamProvider();
                    var items = streamContent.ReadAsMultipartAsync(multipartProvider).Result;

                    foreach (HttpContent item in items.Contents)
                    {
                        string fileName = item.Headers.ContentDisposition.FileName.Replace("\"", "");

                        attachments.Add(fileName, item.ReadAsByteArrayAsync().Result);
                    }

                    var outcome = UnitOfWork.UserFileV1Service.UploadForApi(attachments);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }
    }
}