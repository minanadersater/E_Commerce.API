using E_Commerce.Application.Contracts;
using E_Commerce.Application.Profiles;
using E_Commerce.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application
{
    public static class ApplicationServicesRegisteration
    {
        public static IServiceCollection AddApplicationInServices(this IServiceCollection services)
        {
            services.AddAutoMapper(c => c.AddProfile(new ProductProfile()),typeof(ApplicationServicesRegisteration).Assembly);
            services.AddScoped<IProductServices,ProductServices>(); 
            services.AddScoped<IBasketServices,BasketServices>();
            services.AddScoped<ICacheServices, CacheServices>();
          
            return services;
        }

    }
}
