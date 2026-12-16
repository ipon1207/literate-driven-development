using System.Text.Json.Serialization;
using Lending.Api;
using Lending.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddDbContext<LendingDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Lending")));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<RuleViolationHandler>();
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
    // null を許さない項目に null が来たら、不具合（500）ではなく入力の誤り（400）として返す
    options.SerializerOptions.RespectNullableAnnotations = true;
    // 既定では "3" のような文字列の数字も受け付け、TypeScript の型が string | number になってしまう
    options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
});
builder.Services.AddOpenApi(options => options.AddDocumentTransformer((document, _, _) =>
{
    document.Info.Title = "備品貸出 API";
    document.Info.Description = "備品を借りる、延長する、返すための API。";
    document.Servers = [];
    return Task.CompletedTask;
}));

var app = builder.Build();

app.UseExceptionHandler(new ExceptionHandlerOptions
{
    // 開発環境では読み取れない入力も例外になるので、本番と同じ 400 に揃える
    StatusCodeSelector = exception =>
        exception is BadHttpRequestException bad ? bad.StatusCode : StatusCodes.Status500InternalServerError,
});
app.MapOpenApi();
app.MapScalarApiReference();
app.MapFeatures();

app.Run();
