using Serilog;

var builder = WebApplication.CreateBuilder(args);


Environment.SetEnvironmentVariable("BASE_DIRECTORY", AppContext.BaseDirectory);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Read from appsettings.json + enrich

var serilogConfiguration = new ConfigurationBuilder()
    .AddJsonFile("Configuration/serilogconfig.json", optional: false, reloadOnChange: true)
    .AddEnvironmentVariables()
    .Build();

Log.Logger = new LoggerConfiguration()
.ReadFrom.Configuration(serilogConfiguration)
.CreateLogger();

builder.Host.UseSerilog();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
