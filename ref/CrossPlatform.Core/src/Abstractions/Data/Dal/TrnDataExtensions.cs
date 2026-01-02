using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using TUFramework.TerranovaORM;

namespace Terranova.CrossPlatform.Core.Abstractions.Data;

[ExcludeFromCodeCoverage]
public static class TrnDataExtensions
{
    /// <summary>
    /// UseMapperBehaviour
    /// </summary>
    /// <param name="cnn">IDbConnection cnn</param>
    /// <param name="mapperBehaviourKind">TrnMapperBehaviourKind mapperBehaviourKind</param>
    /// <returns>IDbConnection</returns>
    public static IDbConnection UseMapperBehaviour(this IDbConnection cnn, TrnMapperBehaviourKind mapperBehaviourKind)
    {
        switch (mapperBehaviourKind)
        {
            case TrnMapperBehaviourKind.StandardMapperBehaviour:
                return cnn.UseMapperBehaviour<StandardMapperBehaviour>();

            case TrnMapperBehaviourKind.StandardAnsiDefaultMapperBehaviour:
                return cnn.UseMapperBehaviour<StandardAnsiDefaultMapperBehaviour>();

            case TrnMapperBehaviourKind.TerranovaAnsiDefaultMapperBehaviour:
                return cnn.UseMapperBehaviour<TerranovaAnsiDefaultMapperBehaviour>();

            default:
                return cnn.UseMapperBehaviour<TerranovaMapperBehaviour>();
        }
    }

    /// <summary>
    /// GetDbStringParameterKind
    /// DbType.AnsiString, default is DbType.String
    /// </summary>
    /// <param name="mapperBehaviourKind"></param>
    /// <returns>DbType</returns>
    public static DbType GetDbStringParameterKind(this TrnMapperBehaviourKind mapperBehaviourKind)
    {
        switch (mapperBehaviourKind)
        {
            case TrnMapperBehaviourKind.TerranovaAnsiDefaultMapperBehaviour:
                return DbType.AnsiString;

            default:
                return DbType.String;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public static string ExtractValueFromConnectionString(this string connectionString, string key)
    {
        TrnGuard.ThrowIfNullOrWhitespace(connectionString, nameof(connectionString));
        TrnGuard.ThrowIfNullOrWhitespace(key, nameof(key));

        string normalizedKey = key.Trim().Replace(" ", @"\s+");

        var regexUserId = new Regex(@$"\b{normalizedKey}\s*=\s*([^;]+?)\s*(?:;.*)?$", RegexOptions.IgnoreCase);
        var match = regexUserId.Match(connectionString);
        var value = match.Groups[1].Value;
        
        return value;
    }
}