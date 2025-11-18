var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddHttpClient()
    .AddAppCors(builder.Configuration)
    .AddAppControllers()
    .AddAppLocalization()                  
    .AddAppDbContext(builder.Configuration)
    .AddAppServices()
    .AddAppValidation()                     
    .AddAppSwagger();

var app = builder.Build();


await AddAppServicesExtensions.SeedDataAsync(app.Services);


var locOptions = app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>();
app.UseRequestLocalization(locOptions.Value);

app.UseAppMiddlewares();
app.UseAppSwaggerUI();

app.MapControllers();

await app.RunAsync();
