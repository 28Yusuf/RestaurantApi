using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Persistence.Data;
using Persistence.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen(options =>
         {
             options.SwaggerDoc("v1", new OpenApiInfo { Title = "Restaurant API", Version = "v1" });
             options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme
             {
                 Name = "Authorization",
                 In = ParameterLocation.Header,
                 Type = SecuritySchemeType.ApiKey,
                 Scheme = JwtBearerDefaults.AuthenticationScheme
             });
             //options.AddSecurityRequirement(new OpenApiSecurityRequirement
             //{
             //       {
             //           new OpenApiSecurityScheme
             //           {
             //               //Reference=new OpenApiReference
             //               //{
             //               //    Type=ReferenceType.SecurityScheme,
             //               //    Id=JwtBearerDefaults.AuthenticationScheme
             //               //},
             //               Scheme="Oauth2",
             //               Name=JwtBearerDefaults.AuthenticationScheme,
             //               In=ParameterLocation.Header
             //           },
             //           new List<string>()
             //       }
             //});
         });

builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddPersistenceServices();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
