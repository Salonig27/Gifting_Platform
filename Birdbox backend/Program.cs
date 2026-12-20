using Birdbox.DataAccess;
using Birdbox.DataAccess.Interfaces;
using Birdbox.DataAccess.Seed;
using Birdbox.Services;
using Birdbox.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IProductDataAccess, ProductDataAccess>();

builder.Services.AddScoped<IProductService, ProductService>();

builder.Services.AddScoped<IRecipientDataAccess, RecipientDataAccess>();

builder.Services.AddScoped<IRecipientService, RecipientService>();

builder.Services.AddScoped<IAddressDataAccess, AddressDataAccess>();

builder.Services.AddScoped<IAddressService, AddressService>();

builder.Services.AddScoped<IOrderDetailDataAccess, OrderDetailDataAccess>();

builder.Services.AddScoped<IOrderDetailService, OrderDetailService>();

builder.Services.AddScoped<SeedDataSeeder>();

builder.Services.AddScoped<ImagePathSchemaUpdater>();

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 52_428_800;
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendDev", policy =>
    {
        policy
            .SetIsOriginAllowed(_ => true)
            .AllowAnyHeader()
            .WithMethods("POST");
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var schemaUpdater = scope.ServiceProvider.GetRequiredService<ImagePathSchemaUpdater>();
    await schemaUpdater.ApplyAsync();

    var seeder = scope.ServiceProvider.GetRequiredService<SeedDataSeeder>();
    await seeder.SeedAsync();
}

//Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("FrontendDev");

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
