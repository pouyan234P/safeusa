using safeusa.Persistence.Auth;
using safeusa.Persistence.Email;
using safeusa.application.Contracts;
using safeusa.Persistence.ExternalApis;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using safeusa.application.IRepository;
using safeusa.domain;
using safeusa.Persistence.Repository;
using safeusa.presistence.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.Persistence
{
    public static class persistenceServicesRegistration
    {
        public static IServiceCollection configurePersistenceServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<safeusaDB>(options => options.UseSqlServer(configuration.GetConnectionString("myconn")));
            services.AddScoped(typeof(IGenericRepository<>),typeof(genericRepository<>));
            services.AddScoped<IItemRepository,ItemRepository>();
            services.AddScoped<IRecallRepository,RecallRepository>();
            services.AddScoped<IRecallmatchRepository,RecallmatchRepository>();
<<<<<<< HEAD
            services.AddScoped<IAuthformRepository, AuthformRepository>();
            IdentityBuilder builder = services.AddIdentityCore<User>();
=======

            // Email: real SMTP when Email:Host is set, otherwise only write emails to the log.
            services.Configure<emailOptions>(configuration.GetSection(emailOptions.Section));
            if (string.IsNullOrWhiteSpace(configuration[$"{emailOptions.Section}:Host"]))
                services.AddSingleton<IEmailSender, LogEmailSender>();
            else
                services.AddSingleton<IEmailSender, SmtpEmailSender>();

            // Government recall APIs
            services.AddHttpClient<INhtsaRecallClient, NhtsaRecallClient>(c =>
            {
                c.BaseAddress = new Uri("https://api.nhtsa.gov/");
                c.Timeout = TimeSpan.FromSeconds(30);
            });
            services.AddHttpClient<INhtsaEquipmentRecallClient, NhtsaEquipmentRecallClient>(c =>
            {
                c.Timeout = TimeSpan.FromMinutes(10);             // one big file with every NHTSA recall
                c.DefaultRequestHeaders.UserAgent.ParseAdd("SafeUSA/1.0 (recall alerts)");
            });
            services.AddHttpClient<ICpscRecallClient, CpscRecallClient>(c =>
            {
                c.BaseAddress = new Uri("https://www.saferproducts.gov/RestWebServices/");
                c.Timeout = TimeSpan.FromSeconds(60);            // the first import can be a year of recalls
            });
            services.AddHttpClient<IFsisRecallClient, FsisRecallClient>(c =>
            {
                c.BaseAddress = new Uri("https://www.fsis.usda.gov/");
                c.Timeout = TimeSpan.FromSeconds(120);            // one big download with every recall
                c.DefaultRequestHeaders.Accept.ParseAdd("application/json");
                c.DefaultRequestHeaders.UserAgent.ParseAdd("SafeUSA/1.0 (recall alerts)");
            });
            services.AddHttpClient<IFdaRecallClient, FdaRecallClient>(c =>
            {
                c.BaseAddress = new Uri("https://api.fda.gov/");
                c.Timeout = TimeSpan.FromSeconds(60);
            });
            // ASP.NET Core Identity: users, password hashing, roles, lockout.
            IdentityBuilder builder = services.AddIdentityCore<User>(opt =>
            {
                opt.User.RequireUniqueEmail = true;                     // one account per email
                opt.Password.RequiredLength = 8;
                opt.Password.RequireDigit = true;
                opt.Password.RequireLowercase = true;
                opt.Password.RequireUppercase = true;
                opt.Password.RequireNonAlphanumeric = false;
                opt.Lockout.MaxFailedAccessAttempts = 5;                // 5 wrong passwords...
                opt.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);   // ...lock the account for 5 minutes
                opt.Lockout.AllowedForNewUsers = true;
            });
>>>>>>> fb66dee1e818c1a8315d156a445b8670641d0779

            // Explicitly using the custom Role class
            builder = new IdentityBuilder(builder.UserType, typeof(Role), builder.Services);

            // Wiring up the Database Context
            builder.AddEntityFrameworkStores<safeusaDB>();

            // Adding Managers and Validators
            builder.AddRoleValidator<RoleValidator<Role>>();
            builder.AddRoleManager<RoleManager<Role>>();
            builder.AddSignInManager<SignInManager<User>>();

            services.AddScoped<IAuthformRepository, AuthformRepository>();
            services.AddSingleton<ITokenService, JwtTokenService>();
            return services;
        }
    }
}
