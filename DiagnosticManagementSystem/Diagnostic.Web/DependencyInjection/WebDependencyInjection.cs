using Diagnostic.Common;

namespace Diagnostic.Web.DependencyInjection
{
    public static class WebDependencyInjection
    {
        public static IServiceCollection AddWebServices(this IServiceCollection services)
        {
            services.AddScoped<IDbLogger, DbLogger>();
            return services;
        }
    }
}
