using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SwashbucklerDiary.Rcl.Extensions;
using SwashbucklerDiary.WebAssembly;
using SwashbucklerDiary.WebAssembly.Extensions;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<Routes>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddSingleton(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddBlazoredLocalStorageAsSingleton();

await builder.Services.AddFileSystem();

await builder.Services.AddMasaBlazorConfig(builder.HostEnvironment.BaseAddress);

builder.Services.AddSqlSugarConfig(SQLiteConstants.ConnectionString, SQLiteConstants.PrivacyConnectionString, SQLiteConstants.LogConnectionString);

builder.Services.AddSerilogConfig(SQLiteConstants.LogDatabasePath);

builder.Services.AddDependencyInjection();

await builder.Build().RunAsync();
