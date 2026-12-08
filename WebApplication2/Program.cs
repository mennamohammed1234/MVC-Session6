using Microsoft.EntityFrameworkCore;
using WebApplication2.Dataseeding;
using WebApplication2.Dbcontext;
using WebApplication2.Extensions;
using WebApplication2.reposetaries.clacces;
using WebApplication2.reposetaries.interfaces;
using WebApplication2.Service.clacss;
using WebApplication2.Service.Intefaces;

namespace WebApplication2
{
    public class Program
    {
        public static   async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<Gymcontxt>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddScoped<Iplan, Plan>();
            builder.Services.AddScoped<IMembershiprepocs, Membershiprepo>();
            builder.Services.AddScoped<ITrainerRepo, TrainerRepo>();
            builder.Services.AddScoped<IMemberRepo, MemberRepo>();
            builder.Services.AddScoped<IMembershipService, MembershipService>();

            builder.Services.AddScoped<IplaneSevice, PlaneService>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<IAttachment, Attachment>();
            builder.Services.AddScoped<ITrainerService, TrainerServic>();

            builder.Services.AddAutoMapper(config => config.AddProfile(new Profils.Profile()));

            builder.Services.AddScoped(typeof(IGenaricReposatory<>), typeof(GenaricReposatory<>));


            var app = builder.Build();

            await app.seedandmigrateasync();
            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
