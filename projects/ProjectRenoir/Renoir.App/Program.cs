using Renoir.Application.Interfaces;
using Renoir.Application.Services;
using Renoir.App.Components;
using Renoir.Application.Settings;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Caching.Memory;
using Renoir.App.Hubs;
using Renoir.App.Services;
using Renoir.Domain.Services;
using Renoir.Application.Events;
using Renoir.Application.Features.Documents;
using Renoir.Application.Modules.AccessControl;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddControllers();

builder.Services.AddScoped<
    IProductCatalogService,
    DemoProductCatalogService>();
builder.Services.AddMemoryCache();

builder.Services.AddScoped<
    DemoDocumentCatalogService>();

builder.Services.AddScoped<IDocumentCatalogService>(
    serviceProvider =>
        new CachedDocumentCatalogService(
            serviceProvider.GetRequiredService<
                DemoDocumentCatalogService>(),
            serviceProvider.GetRequiredService<
                IMemoryCache>()
        )
);

builder.Services.AddScoped<
    IProductMembershipStore,
    DemoProductMembershipStore>();

builder.Services.AddScoped<PermissionEvaluationService>();

builder.Services.AddScoped<DocumentAccessService>();

builder.Services.AddOpenApi();

builder.Services
    .AddOptions<DocumentQuerySettings>()
    .Bind(builder.Configuration.GetSection(
        DocumentQuerySettings.SectionName))
    .Validate(
        settings => settings.MaxSummaryResults >= 1 &&
                    settings.MaxSummaryResults <= 1000,
        "MaxSummaryResults must be between 1 and 1000."
    )
    .ValidateOnStart();

builder.Services.AddSingleton<DocumentQuerySettings>(
    serviceProvider => serviceProvider
        .GetRequiredService<IOptions<DocumentQuerySettings>>()
        .Value
);

builder.Services.AddSingleton<ProductPermissionPolicy>();

builder.Services.AddSignalR();

builder.Services.AddScoped<
    IDocumentNotificationService,
    SignalRDocumentNotificationService>();

builder.Services.AddSingleton<
    IDomainEventHandler,
    DocumentLifecycleLoggingHandler>();

builder.Services.AddSingleton<DomainEventDispatcher>();
builder.Services.AddScoped<DocumentPublicationService>();

builder.Services.AddScoped<GetDocumentSummariesEndpoint>();

builder.Services.AddScoped<
    IProductAccessModule,
    ProductAccessModule>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{   
     app.MapHub<DocumentNotificationHub>(
        "/hubs/document-notifications"
    );
    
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