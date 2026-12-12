using safeusa.application.Services;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using safeusa.application.Behaviours;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application
{
    public static class applicationServiceRegistration
    {
        public static IServiceCollection ConfigureApplicationService(this IServiceCollection services)
        {
            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            services.AddMediatR(Assembly.GetExecutingAssembly());
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            // Register the validation pipeline behavior
            services.AddTransient(typeof(IPipelineBehavior<,>),typeof(ValidationBehaviour<,>));

            // Recall matching
            services.AddSingleton<recallMatcher>();             // pure rules, no state
            services.AddScoped<recallMatchingService>();        // uses the repositories (scoped DbContext)
            services.AddSingleton<recallEmailBuilder>();        // writes the recall emails
            return services;
        }

    }
}
