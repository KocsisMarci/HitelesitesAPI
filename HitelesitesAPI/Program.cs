using HitelesitesAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddDbContext<HitelesitContext>(options => {
    string connStr = builder.Configuration.GetConnectionString("HitelesitConnection"); options.UseMySQL(connStr);
});

builder.Services.AddAuthentication("Bearer")
                .AddJwtBearer("Bearer", options =>
                {
                    options.Authority = "http://localhost:5000"; // Az IdentityServer címe
                    options.RequireHttpsMetadata = false;
                    options.TokenValidationParameters.ValidateAudience = true; // Kezdésnek volt kikapcsolva
                    options.Audience = "HitelesitesAPI";

                    // TILTSD LE az alapértelmezett Microsoft claim átnevezést, hogy a "role" tényleg "role" maradjon
                    options.MapInboundClaims = false;

                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = false, // Ha nincs ApiResource definiálva, ezt állítsd false-ra
                        ValidateLifetime = true,

                        // KÖTELEZŐ: Így tudja a [Authorize(Roles = "...")] hogy a "role" tömb elemei a szerepkörök
                        NameClaimType = "name",
                        RoleClaimType = "role"
                    };
                });




var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json","v1"));
}

//app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
