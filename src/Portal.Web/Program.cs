using Portal.Web.Composition;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddIdentityModule(builder.Configuration);
builder.Services.AddDirectoryModule(builder.Configuration);
builder.Services.AddClockingModule(builder.Configuration);
builder.Services.AddExportModule(builder.Configuration);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages().RequireAuthorization();
app.MapClockingEndpoints();

app.Run();

public partial class Program
{
}
