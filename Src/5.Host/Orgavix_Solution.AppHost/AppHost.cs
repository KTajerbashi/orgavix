#pragma warning disable ASPIREDOTNETPROJECT001

var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("orgavix-webapi", @"..\..\4.EndPoints\Orgavix.WebApi\Orgavix.WebApi.csproj");
builder.AddDotnetProject("orgavix-webapp", @"..\..\4.EndPoints\Orgavix.WebApp\Orgavix.WebApp.csproj");

builder.Build().Run();