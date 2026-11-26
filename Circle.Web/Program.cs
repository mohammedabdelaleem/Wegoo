using Wegoo.Web.Areas.Admin.Infrastructure;
using Microsoft.AspNetCore.StaticFiles;
using Stripe;
using Wegoo.Infrastructure.Hubs;
using Wegoo.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDependencies(builder.Configuration);


var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
  app.UseExceptionHandler("/Home/Error");
  app.UseHsts();
}


// Handle 404 (page not found)
app.UseStatusCodePagesWithReExecute("/Home/NotFound");

app.UseHttpsRedirection();



var provider = new FileExtensionContentTypeProvider();

provider.Mappings[".avif"] = "image/avif";

app.UseStaticFiles(new StaticFileOptions
{
    ContentTypeProvider = provider
});


app.UseRouting();

StripeConfiguration.ApiKey = builder.Configuration.GetSection("StripeKeys:SecretKey").Get<string>();

app.UseAuthentication();
app.UseAuthorization();

app.UseSession();

// shows a 503 page to visitors while "Maintenance mode" is on (Admin > Settings)
app.UseMiddleware<MaintenanceModeMiddleware>();

app.MapControllerRoute(
    name: "admin",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


app.MapHub<NotificationsHub>("/notificationHub");

app.Run();