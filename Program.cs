using _11klassiekers_2027_back.DB;
using _11klassiekers_2027_back.Helpers;
using _11klassiekers_2027_back.Interfaces;
using Microsoft.EntityFrameworkCore;
using Resend;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DB_Context>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddOptions();
builder.Services.AddHttpClient<ResendClient>();
builder.Services.Configure<ResendClientOptions>(options =>
{
    options.ApiToken = builder.Configuration["RESEND_APITOKEN"]
        ?? throw new InvalidOperationException("RESEND_APITOKEN is niet ingesteld.");
});
builder.Services.AddTransient<IResend, ResendClient>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddPolicy("DevCors", policy =>
    {
        policy
            .WithOrigins("https://localhost:5173", "https://wiap.wervik.be")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
builder.Services.AddScoped<IAuthProvider, AuthProvider>();
builder.Services.AddScoped<EmailSender>();
builder.Services.AddHttpClient<ICheckTurnstile, CheckTurnstile>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        // sw.js mag niet in de Cloudflare- of browsercache blijven hangen.
        if (ctx.File.Name.Equals("index.html", StringComparison.OrdinalIgnoreCase)
            || ctx.File.Name.Equals("sw.js", StringComparison.OrdinalIgnoreCase))
        {
            ctx.Context.Response.Headers["Cache-Control"] =
                "no-cache, no-store, must-revalidate";
            ctx.Context.Response.Headers["Pragma"] = "no-cache";
            ctx.Context.Response.Headers["Expires"] = "0";
        }
    }
});
app.UseCors("DevCors");
app.MapControllers();
app.MapFallbackToFile("index.html");
app.Run();
