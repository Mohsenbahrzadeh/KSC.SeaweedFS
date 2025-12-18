
using KSC.SeaweedFS.Core.Interfaces;
using KSC.SeaweedFS.Infrastructure.Storage.SeaweedFS;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

builder.Services.Configure<SeaweedFsOptions>(builder.Configuration.GetSection("SeaweedFS"));
builder.Services.AddHttpClient<IFileStorageService, SeaweedFileStorageService>();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();