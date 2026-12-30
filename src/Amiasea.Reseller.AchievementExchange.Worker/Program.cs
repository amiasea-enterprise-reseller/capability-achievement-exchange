using Wolverine;

var builder = Host.CreateApplicationBuilder(args);

builder.UseWolverine(opts => { });

builder.Build().Run();
