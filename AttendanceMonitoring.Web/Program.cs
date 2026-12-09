using AttendanceMonitoring.Web.Shared;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using AttendanceMonitoring.Web.Modules.IdentityAccess.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using AttendanceMonitoring.Web.Modules.AcademicStructure.Data;
using AttendanceMonitoring.Web.Modules.AcademicStructure.Contracts;
using AttendanceMonitoring.Web.Modules.AcademicStructure.Services;
using AttendanceMonitoring.Web.Modules.Attendance.Data;
using AttendanceMonitoring.Web.Modules.Attendance.Services;
using AttendanceMonitoring.Web.Modules.IdentityAccess.Contracts;
using AttendanceMonitoring.Web.Modules.IdentityAccess.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<MongoSettings>(builder.Configuration.GetSection("Mongo"));
builder.Services.AddSingleton<IMongoClient>(sp =>
    new MongoClient(sp.GetRequiredService<IOptions<MongoSettings>>().Value.ConnectionString));
builder.Services.AddSingleton(sp =>
    sp.GetRequiredService<IMongoClient>().GetDatabase(
        sp.GetRequiredService<IOptions<MongoSettings>>().Value.DatabaseName));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddSingleton<UserStorage>();
builder.Services.AddSingleton<DatabaseSeeder>();

builder.Services.AddSingleton<AcademicStructureStorage>();

builder.Services.AddScoped<AcademicStructureService>();
builder.Services.AddScoped<IAcademicStructureLookup>(provider =>
    provider.GetRequiredService<AcademicStructureService>());

builder.Services.AddSingleton<IAttendanceStorage, AttendanceStorage>();

builder.Services.AddScoped<AttendanceService>();

builder.Services.AddScoped<AccessPolicyService>();
builder.Services.AddScoped<IAccessPolicy>(provider =>
    provider.GetRequiredService<AccessPolicyService>());

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<IMongoDatabase>();
    db.RunCommand<BsonDocument>(new BsonDocument("ping", 1));
    Console.WriteLine("MongoDB connected.");

    scope.ServiceProvider.GetRequiredService<DatabaseSeeder>().Seed();
    Console.WriteLine("Seed data checked.");
}//Checks its all connected

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
