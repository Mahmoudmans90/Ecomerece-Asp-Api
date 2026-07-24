using Ecomerece.Application.Contructs;
using Ecomerece.Application.Profiles;
using Ecomerece.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application
{
    public static class ApplicationServicesRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(c => c.AddProfile(new ProductProfile()) , typeof(ApplicationServicesRegistration).Assembly);
            services.AddScoped<IProductService, ProductServices>();
            services.AddScoped<IBasketService, BasketService>();
            services.AddScoped<ICachService, CachServices>();
            services.AddScoped<IIdentityServices, IdentityServices>();
            services.AddScoped<IAuthServices, AuthServices>();
            services.AddScoped<ITokenServices, TokenServices>();
            services.AddScoped<IPaymentServices, PaymentServices>();
            services.AddScoped<IOrderServices, OrderServices>();
            return services;
        }
    }
}
