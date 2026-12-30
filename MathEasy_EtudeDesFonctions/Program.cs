using MathEasy_EtudeDesFonctions.Components;
using MathEasy_EtudeDesFonctions.Data;
using MathEasy_EtudeDesFonctions.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContextFactory<MathEasyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MathEasyDB")));

builder.Services.AddSingleton<ComplexCalculator>();
builder.Services.AddSingleton<FunctionStudyService>();
builder.Services.AddSingleton<ParabolaService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/PageIntrouvable");
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
