using System.Reflection;

namespace Lending.Api;

/// <summary>操作1つの HTTP の入口。実装すると、起動時に自動で登録される。</summary>
/// <remarks>
/// OpenAPI での名前と分類は、フォルダーの名前から付ける。
/// 手で書くと、フォルダーを動かしたときにずれるため。
/// </remarks>
public interface IEndpoint
{
    /// <summary>URL と処理を結び付ける。</summary>
    /// <param name="routes">登録先。</param>
    /// <returns>登録した入口。</returns>
    static abstract RouteHandlerBuilder Map(IEndpointRouteBuilder routes);
}

/// <summary><see cref="IEndpoint"/> をまとめて登録する。</summary>
public static class EndpointRegistration
{
    /// <summary>このアセンブリにあるすべての入口を登録する。</summary>
    /// <param name="routes">登録先。</param>
    public static void MapFeatures(this IEndpointRouteBuilder routes)
    {
        var register = typeof(EndpointRegistration).GetMethod(nameof(Register), BindingFlags.NonPublic | BindingFlags.Static)!;
        foreach (var type in typeof(IEndpoint).Assembly.GetTypes()
            .Where(type => type.IsClass && type.IsAssignableTo(typeof(IEndpoint)))
            .OrderBy(type => type.FullName, StringComparer.Ordinal))
        {
            register.MakeGenericMethod(type).Invoke(null, [routes]);
        }
    }

    private static void Register<TEndpoint>(IEndpointRouteBuilder routes) where TEndpoint : IEndpoint
    {
        // 例: Lending.Api.Features.Loans.BorrowEquipment
        var path = typeof(TEndpoint).Namespace!.Split('.');
        TEndpoint.Map(routes).WithName(path[^1]).WithTags(path[^2]);
    }
}
