using Microsoft.EntityFrameworkCore;
using TaskBackend.Context;
using TaskBackend.Reposatory;
using TaskBackend.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<EmployeeContext>(option =>
option.UseLazyLoadingProxies(true).UseSqlServer(builder.Configuration.GetConnectionString("con") ??
    throw new InvalidOperationException(message: "No Connection string was found"))
);


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IAdditionalPropertiesRepo, AdditionalPropertiesRepo>();
builder.Services.AddScoped<IEmpRepo, EmpRepo>();
builder.Services.AddScoped<IEmployeeService, EmpService>();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseCors("AllowAll");
app.MapControllers();

app.Run();
