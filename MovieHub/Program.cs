using Microsoft.EntityFrameworkCore;
using MovieHub.Data;
using MovieHub.Components;
using Microsoft.AspNetCore.Http.HttpResults;
using MovieHub.Api;
using MovieHub.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddDbContextFactory<MovieHubContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default")));
     
builder.Services.AddQuickGridEntityFrameworkAdapter();
builder.Services.AddOpenApi();




var app = builder.Build();
var factory = app.Services
    .GetRequiredService<IDbContextFactory<MovieHubContext>>();
await using (var db = await factory.CreateDbContextAsync())
{
    await db.Database.MigrateAsync();
}
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

var api = app.MapGroup("/api");

api.MapGet("/movies",
    async Task<Ok<List<MovieDto>>> (IDbContextFactory<MovieHubContext> f) =>
{
    await using var db = await f.CreateDbContextAsync();
    var data = await db.Movies
        .Select(x => new MovieDto(x.Id, x.Title, x.Director!.Name, x.Genre!.Name, x.DurationMinutes))
        .ToListAsync();
    return TypedResults.Ok(data);
});

api.MapGet("/movies/{id:int}",
    async Task<Results<Ok<MovieDto>, NotFound>> (
        int id, IDbContextFactory<MovieHubContext> f) =>
{
    await using var db = await f.CreateDbContextAsync();
    var movie = await db.Movies
        .Where(x => x.Id == id)
        .Select(x => new MovieDto(x.Id, x.Title, x.Director!.Name, x.Genre!.Name, x.DurationMinutes))
        .FirstOrDefaultAsync();
    return movie is null
        ? TypedResults.NotFound()
        : TypedResults.Ok(movie);
});

api.MapGet("/summary",
    async Task<Ok<List<SummaryRow>>> (IDbContextFactory<MovieHubContext> f) =>
{
    await using var db = await f.CreateDbContextAsync();
    return TypedResults.Ok(await SummaryCalculator.ByDirectorAsync(db.Movies));
});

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

app.Run();
