using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddRazorPages();
builder.Services.AddHttpClient<EtaAuthService>();
builder.Services.AddHttpClient<EtaInvoiceService>();

// ✅ CORS configured for Blazor port 7188
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor", policy =>
    {
        policy.WithOrigins("https://localhost:7188") // Your Blazor port
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.MapOpenApi();

if (app.Environment.IsDevelopment())
{
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

// ✅ Enable CORS before MapControllers
app.UseCors("AllowBlazor");

app.UseAuthorization();

app.MapControllers();
app.MapRazorPages();

app.Run();