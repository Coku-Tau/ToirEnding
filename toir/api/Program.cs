using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ToirApi.Features;
using ToirApi.Common;
using ToirApi.Data;

var builder = WebApplication.CreateBuilder(args);

var conn = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ToirContext>(o => o.UseNpgsql(conn));

builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower);

builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

//builder.Services.AddAuthentication();
//builder.Services.AddAuthorization();

var app = builder.Build();

app.MapOpenApi();

//app.UseAuthentication();
//app.UseAuthorization();

app.MapEquipment();
app.MapWorkOrder();
app.MapSchedule();
app.MapMainTypes();
app.MapAuth();

app.Run();

