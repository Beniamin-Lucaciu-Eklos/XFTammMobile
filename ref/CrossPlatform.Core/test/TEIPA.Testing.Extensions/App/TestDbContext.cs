using System;
using Terranova.AspNetCore.Abstractions;

namespace Terranova.CrossPlatform.Core.TEIPA.Testing.Extensions.Tests;

public class TestDbContext : IDbContext
{
    public const string LocalConnectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=AMDMR; Max Pool Size=200;";

    public static readonly string TestUserName = $"{Environment.UserName}-Test";
}
