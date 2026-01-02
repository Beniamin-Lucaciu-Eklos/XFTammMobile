using System.Net.Http;
using System.Web.Http;
using Terranova.WebApi.Controllers;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public static class TestControllerExtensions
    {
        public static T SetupForTest<T>(this T controller)
            where T : ITrnWebApiController
        {
            if (controller.Request == null)
                controller.Request = new HttpRequestMessage();

            if (controller.Configuration == null)
                controller.Configuration = new HttpConfiguration();

            return controller;
        }
    }
}
