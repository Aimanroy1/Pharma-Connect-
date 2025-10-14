using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Project
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
          
            
            builder.Services.AddDbContext<CandidateContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("CandidateContext")
                        ?? throw new InvalidOperationException("Connection string 'CandidateContext' not found."),
                    sql =>
                    {
                        sql.EnableRetryOnFailure(10, TimeSpan.FromSeconds(30), null);
                        sql.CommandTimeout(120);
                    }
                ));

            builder.Services.AddScoped<AdminService>();
            builder.Services.AddScoped<EmailService>();
            builder.Services.AddScoped<QRCodeService>();
            builder.Services.AddScoped<KnowledgeBaseService>();

            builder.Services.AddHttpClient();
            builder.Services.AddControllersWithViews();

            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            builder.Services.AddSingleton<GeminiChatService>();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<CandidateContext>();
                try
                {
                    context.Database.SetCommandTimeout(60);
                    context.Database.Migrate();
                    context.SeedData();

                    ImageUpdater.UpdateProductImages(context);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Database initialization error: {ex.Message}");
                }
            }

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }

            var allowHttp = Environment.GetEnvironmentVariable("ALLOW_HTTP") == "true";
            if (!allowHttp)
            {
                app.UseHttpsRedirection();
                app.UseHsts();
            }

            app.UseStaticFiles();
            app.UseRouting();
            app.UseSession();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}

public static class ImageUpdater
{
    public static void UpdateProductImages(CandidateContext context)
    {
        var products = context.Products.ToList();
        
        foreach (var product in products)
        {
            switch (product.Name)
            {
                case "Paracetamol 500mg":
                    product.Image = "/uploads/download.jpeg";
                    break;
                case "Amoxicillin 250mg":
                    product.Image = "/uploads/download (1).jpeg";
                    break;
                case "Ibuprofen 400mg":
                    product.Image = "/uploads/download (2).jpeg";
                    break;
                case "Vitamin C 1000mg":
                    product.Image = "/uploads/download (3).jpeg";
                    break;
                case "Cough Syrup":
                    product.Image = "/uploads/download (4).jpeg";
                    break;
                case "Multivitamin Complex":
                    product.Image = "/uploads/download (5).jpeg";
                    break;
                case "Aspirin 75mg":
                    product.Image = "/uploads/images.jpeg";
                    break;
                case "Cephalexin 500mg":
                    product.Image = "/uploads/images (1).jpeg";
                    break;
                default:
                    if (product.Image.StartsWith("/images/products/") || 
                        string.IsNullOrEmpty(product.Image) || 
                        !product.Image.StartsWith("/uploads/"))
                    {
                        product.Image = "/uploads/download.jpeg";
                    }
                    break;
            }
        }
        
        context.SaveChanges();
        Console.WriteLine("Product images updated successfully!");
    }
}
