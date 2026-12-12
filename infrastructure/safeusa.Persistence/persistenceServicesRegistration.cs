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
            services.AddScoped<IAuthformRepository, AuthformRepository>();
            IdentityBuilder builder = services.AddIdentityCore<User>();

            // Explicitly using the custom Role class
            builder = new IdentityBuilder(builder.UserType, typeof(Role), builder.Services);

            // Wiring up the Database Context
            builder.AddEntityFrameworkStores<safeusaDB>();

            // Adding Managers and Validators
            builder.AddRoleValidator<RoleValidator<Role>>();
            builder.AddRoleManager<RoleManager<Role>>();
            builder.AddSignInManager<SignInManager<User>>();
            return services;
        }
    }
}
