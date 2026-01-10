using EtaBlazor.Components;
using EtaBlazor.Models;
using EtaBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<InvoiceDraft>();

// ✅ This should be correct now
builder.Services.AddHttpClient<BackendApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7081/"); // Backend port
    client.Timeout = TimeSpan.FromSeconds(30);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();