using Hangfire;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.FileProviders.Physical;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Models;
using SwimGo.API.Swagger;
using SwimGo.Application;
using SwimGo.Application.Filters;
using SwimGo.Application.Mapper;
using SwimGo.Application.Middlewares;
using SwimGo.Application.Services.Interfaces;
using SwimGo.Core;
using SwimGo.Core.Global;
using SwimGo.Infrastructure;
using SwimGo.Infrastructure.Data;
using SwimGo.Infrastructure.Notifications;
using System;
using System.Globalization;
using System.IO;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;


var builder = WebApplication.CreateBuilder(args);
//config appsettings
var config = new AppSettingsConfiguration();
builder.Configuration.Bind(config);
//services.AddSingleton(config);

//call Dependency Injection Methods from other layers
builder.Services.AddAuthInfrastructureDependencyInjection(config);

builder.Services.AddAuthApplicationDependencyInjection(config);
builder.Services.AddHangfire(x => x.UseSqlServerStorage(config.ConnectionStrings.SwimGoDB));
builder.Services.AddHangfireServer();

//services.AddControllers();
builder.Services.AddControllers(options =>
{
    //add filter by instance
    options.Filters.Add(new InputValidationActionFilter());
    //add filter By the type 
    options.Filters.Add(typeof(InputValidationActionFilter));
});

//disable default model validation, because we handle this in InputValidationActionFilter and LoggingMiddleware.
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

// Adding Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;

}).AddCookie()
    .AddGoogle(GoogleDefaults.AuthenticationScheme, options =>
{
    options.ClientId = "380138443008-puqtp6bong7gq4i6qgla2isq0hbqlhhv.apps.googleusercontent.com";
    options.ClientSecret = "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";
    options.Scope.Add("https://www.googleapis.com/auth/userinfo.profile");
    options.Scope.Add("https://www.googleapis.com/auth/user.phonenumbers.read");
    options.ClaimActions.MapJsonKey("urn:google:picture", "picture", "url");
    options.ClaimActions.MapJsonKey("urn:google:phone_number", "phone", "url");
})
     .AddOpenIdConnect("Apple", options =>
     {
         options.Authority = "https://appleid.apple.com"; // disco doc: https://appleid.apple.com/.well-known/openid-configuration

         options.ClientId = "com.SwimGo-eg.SwimGo"; // Service ID
         options.CallbackPath = "/api/Authenticate/apple-callback"; // corresponding to your redirect URI

         options.ResponseType = "code id_token"; // hybrid flow due to lack of PKCE support
         options.ResponseMode = "form_post"; // form post due to prevent PII in the URL
         options.DisableTelemetry = true;
         
         //options.ClientSecret= AppleTokenGenerator.CreateClientSecret(); 
         options.Scope.Clear(); // apple does not support the profile scope
         options.Scope.Add("openid");
         options.Scope.Add("email");
         options.Scope.Add("name");

         options.Events.OnRemoteFailure = context =>
         {
             // This event is crucial for debugging remote failures (e.g., Apple's OAuth server returning an error)
             context.HandleResponse(); // Prevents default error handling (e.g., throwing an exception)
             if (context.Failure != null)
             {
                 // Log the full exception details
                 // You can redirect to an error page or show a user-friendly message
                 context.Response.Redirect($"https://webhook.site/ef5594be-bf78-4776-81d7-d4780e81b20d?error={Uri.EscapeDataString(context.Failure.Message)}");
             }
             return Task.CompletedTask;
         };

         options.UsePkce = false; // apple does not currently support PKCE (April 2021)
     })
    


// Adding Jwt Bearer
.AddJwtBearer(options =>
{
    options.SaveToken = true;
    options.RequireHttpsMetadata = false;
    options.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidAudience = config.JWT.Audience,
        ValidIssuer = config.JWT.Issuer,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config.JWT.SecretKey))
    };
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];

                        // If the request is for our hub...
            var path = context.HttpContext.Request.Path;
            if (!string.IsNullOrEmpty(accessToken) &&
                (path.StartsWithSegments("/notify")))
            {
                            // Read the token out of the query string
                context.Token = accessToken;
            }
            return Task.CompletedTask;
        }
    };
})
;
builder.Services.AddAutoMapper(cfg =>
{
    cfg.ShouldMapProperty = p => p.GetMethod.IsPublic || p.GetMethod.IsAssembly;
    cfg.AddProfile<MappingProfile>();
});
builder.Services.AddSignalR();

builder.Services.AddSwaggerGen(swagger =>
{
    //This is to apply global headers for all requests
    swagger.OperationFilter<HeaderOperationFilter>();

    //This is to export enums to front
    swagger.SchemaFilter<EnumSchemaFilter>();

    //This is to generate the Default UI of Swagger Documentation  
    swagger.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "SwimGo.API",
        Description = "SwimGo.API"
    });

    swagger.CustomOperationIds(
            d => (d.ActionDescriptor as ControllerActionDescriptor)?.ControllerName + (d.ActionDescriptor as ControllerActionDescriptor)?.ActionName
        );

    // To Enable authorization using Swagger (JWT)  
    swagger.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' [space] and then your valid token in the text input below.\r\n\r\nExample: \"Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9\"",
    });
    swagger.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "Bearer"
                                }
                            },
                            new string[] {}

                    }
                });
});


var app = builder.Build();
app.UseCors(x => x
               .AllowAnyMethod()
               .AllowAnyHeader()
               .SetIsOriginAllowed(origin => true) // allow any origin
               .AllowCredentials()); // allow credentials

var culture = CultureInfo.CreateSpecificCulture("ar-EG");

var supportedCultures = new[]
{
    culture
};

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(culture),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
});

app.Use((context, next) =>
{
    context.Request.EnableBuffering();
    return next();
});

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
if (config.EnvironmentSettings.EnableSwagger)
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "SwimGo.API v1"));
}
app.UseStaticFiles();


app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

// global error handler
app.UseMiddleware<LoggingMiddleware>();
app.UseHangfireDashboard("/hangFireDashboard", new DashboardOptions
{
    Authorization = new[] { new HangfireAuthorizationFilter() }
});

app.UseEndpoints(endpoints =>
{
    endpoints.MapHub<NotificationHub>("/notify");
    endpoints.MapControllers();
});
app.UseSpa(spa =>
{
    spa.Options.SourcePath = "wwwroot";
});
using (var scope = app.Services.GetService<IServiceScopeFactory>().CreateScope())
{
    scope.ServiceProvider.GetRequiredService<SwimGoContext>().Database.Migrate();
}

JobSchedulerConfig.ConfigureRecurringJobs(app.Services);
try
{
    app.Run();
}
catch (Exception ex)
{
    Console.WriteLine($"Application failed to start: {ex.Message}");
    Console.WriteLine(ex.StackTrace);
    throw;
}
