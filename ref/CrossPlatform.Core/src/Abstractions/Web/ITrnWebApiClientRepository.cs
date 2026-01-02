using System;
using System.Net.Http;
using Terranova.CrossPlatform.Core.Abstractions.Repositories;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions.Users;

namespace Terranova.CrossPlatform.Core.Abstractions.Web
{
    public interface ITrnWebApiClientRepositorySettings<TUser>
        where TUser : ITrnUser
    {
        string ApplicationName { get; set; }
        Func<string> BaseAddress { get; set; }
        string RoutePrefix { get; set; }
        Func<string> EipMode { get; set; }
        Func<TimeSpan> Timeout { get; set; }
        Func<TUser> User { get; set; }
        Func<HttpMessageHandler> HttpMessageHandler { get; set; }
    }

    public interface ITrnWebApiClientRepository<TUser, TUnitOfWork> : ITrnRepository<TUnitOfWork>
        where TUnitOfWork : ITrnUnitOfWork
        where TUser : ITrnUser
    {
        ITrnWebApiClientRepositorySettings<TUser> Settings { get; }
        bool IsOnline { get; }
    }
}