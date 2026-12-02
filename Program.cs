using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
var data = Directory.CreateDirectory(Path.Combine(builder.Environment.ContentRootPath,"App_Data"));
builder.Services.AddDataProtection().PersistKeysToFileSystem(data.CreateSubdirectory("keys"));
builder.Services.AddDbContext<LotteryDb>(o => o.UseSqlite(new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder { DataSource = Path.Combine(data.FullName,"post.db") }.ToString()));
builder.Logging.AddFilter("Microsoft.AspNetCore.Hosting.Diagnostics", LogLevel.Warning);
var app = builder.Build();
using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<LotteryDb>().Database.EnsureCreated();
app.UseStaticFiles();
app.Use(async (ctx,next) => {
    ctx.Response.Headers.CacheControl = "no-store";
    ctx.Response.Headers["Referrer-Policy"] = "no-referrer";
    await next();
});
app.MapRazorPages();
app.Run();