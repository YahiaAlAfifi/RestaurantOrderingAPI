using Microsoft.Extensions.DependencyInjection;
using Orders.Infrastructure.Services.Categories;
using Orders.Infrastructure.Services.Users;
using Orders.Infrastructure.Services.Auth;
using Orders.Infrastructure.Services.Resturants;
using Orders.Infrastructure.HttpRequests;
using Orders.Infrastructure.Services.Sms;


namespace Orders.Infrastructure.Extensions
{
    public static class ServiceContainer
    {
        public static IServiceCollection RegisterServices(
            this IServiceCollection services)
        {
            services.AddTransient<ICategoryService, CategoryService>();
            services.AddTransient<IUserService, UserService>();
            services.AddTransient<IAuthService, AuthService>();
            services.AddTransient<IResturantService, ResturantService>();
            services.AddTransient<
                IHttpRequestService,
                HttpRequestService>();
            services.AddTransient<ISmsService, SmsService>();
            return services;
        }
    }
}
