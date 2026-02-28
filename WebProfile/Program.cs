using WebProfile.Components;
using WebProfile.Endpoints;
using WebProfile.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<PortfolioService>();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.MapContactEndpoint();

app.Run();
