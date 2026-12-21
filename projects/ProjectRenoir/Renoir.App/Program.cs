using Renoir.Application.Interfaces;
using Renoir.Application.Services;
using Renoir.App.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddControllers();

builder.Services.AddScoped<
    IProductCatalogService,
    DemoProductCatalogService>();
builder.Services.AddScoped<
    IDocumentCatalogService,
    DemoDocumentCatalogService>();

builder.Services.AddScoped<
    IProductMembershipStore,
    DemoProductMembershipStore>();

builder.Services.AddScoped<PermissionEvaluationService>();

builder.Services.AddScoped<DocumentAccessService>();

builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "Project Renoir API v1");
    });

    app.MapControllers();

    app.MapGet("/api/status", () =>
    {
        return Results.Ok(new
        {
            Application = "Project Renoir",
            Status = "Running"
        });
    });
}

app.Run();