using PedidoFacil.Application.Interfaces;
using PedidoFacil.Application.Services.Pagamento;
using PedidoFacil.Infrastructure.Controllers;
using PedidoFacil.Infrastructure.DependencyInjection;
using PedidoFacil.Infrastructure.Middlewares;
using PedidoFacil.Infrastructure.Services;
using PedidoFacil.Infrastructure.Swagger;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllerConfiguration();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddInfrastructureJWT(builder.Configuration);
builder.Services.AddInfrastructureSwagger(builder.Configuration);
builder.Services.AddSupabase(builder.Configuration);
builder.Services.AddInfrastructureStorage(builder.Configuration);
builder.Services.AddStripe(builder.Configuration);


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
           .WithOrigins()
           .AllowAnyHeader()
           .AllowAnyMethod();
    });
});


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "PedidoFacil.API v1");
    });
}

app.UseCors("AllowAll");

app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
