// CvSite.Api/Program.cs

using CvSite.Service.Configurations;
using CvSite.Service.Interfaces;
using CvSite.Service.Services;
using Microsoft.Extensions.Caching.Memory;
using System.Reflection;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// הגדרת שם ל-Policy
var AllowAll = "AllowAll";

// *** 1. הוספת CORS Policy ושימוש ב-AllowAnyOrigin ***
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: AllowAll,
                      policy =>
                      {
                          // מאפשר לכל מקור (origin) להתחבר - זה ה"Allow Everyone"
                          policy.AllowAnyOrigin()
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});


// הוספת שירותים למערכת ה-DI
builder.Services.AddControllers();

// *** תצורת Swagger/OpenAPI ***
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
});


// *** תצורת שירותים מותאמים אישית ***

// תצורת אפשרויות GitHub
builder.Services.Configure<GitHubOptions>(builder.Configuration.GetSection(GitHubOptions.GitHub));

// הוספת שירותי מטמון
builder.Services.AddMemoryCache();

// *** רישום שירותי GitHub ***

// 1. רשום את השירות המקורי (GitHubService) תחת השם המפורש שלו.
builder.Services.AddScoped<GitHubService>();

// 2. רשום את השירות המעוצב (CachedGitHubService) כ-IGitHubService.
builder.Services.AddScoped<IGitHubService>(serviceProvider =>
{
    var originalService = serviceProvider.GetRequiredService<GitHubService>();
    var options = serviceProvider.GetRequiredService<IOptions<GitHubOptions>>();
    var memoryCache = serviceProvider.GetRequiredService<IMemoryCache>();

    return new CachedGitHubService(originalService, options, memoryCache);
});


var app = builder.Build();

// *** 2. הפעלת CORS Middleware ***
// הפעלת CORS חייבת לבוא לפני UseAuthorization ו-MapControllers
app.UseCors(AllowAll);


// *** תצורת Pipeline ***

// הפעלת Swagger UI רק בסביבות פיתוח
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();