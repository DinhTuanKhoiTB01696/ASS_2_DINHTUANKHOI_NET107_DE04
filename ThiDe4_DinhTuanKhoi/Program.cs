using ThiDe4_DinhTuanKhoi.DAL;
using ThiDe4_DinhTuanKhoi.DAL;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<OrderDAL>();
builder.Services.AddSingleton<UserDAL>();

// THÊM DÒNG NÀY - RẤT QUAN TRỌNG!
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// THÊM DÒNG NÀY - TRƯỚC UseAuthorization
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();