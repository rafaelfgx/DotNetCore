using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyModel;
using Scrutor;
using System.Reflection;

namespace DotNetCore.IoC;

public static class Extensions
{
    extension(IServiceCollection services)
    {
        public T AddAppSettings<T>() where T : class => services.AddAppSettings<T>(new ConfigurationBuilder().Configuration());

        public T AddAppSettings<T>(string section) where T : class => services.AddAppSettings<T>(new ConfigurationBuilder().Configuration().GetSection(section));

        public void AddClassesMatchingInterfaces(string @namespace)
        {
            if (DependencyContext.Default is null) return;

            var assemblies = DependencyContext.Default.GetDefaultAssemblyNames().Where(assembly => assembly.FullName.StartsWith(@namespace, StringComparison.Ordinal)).Select(Assembly.Load);

            services.Scan(scan => scan.FromAssemblies(assemblies).AddClasses().UsingRegistrationStrategy(RegistrationStrategy.Skip).AsMatchingInterface().WithScopedLifetime());
        }

        public string GetConnectionString(string name)
        {
            using var provider = services.BuildServiceProvider();

            return provider.GetRequiredService<IConfiguration>().GetConnectionString(name);
        }

        private T AddAppSettings<T>(IConfiguration configuration) where T : class
        {
            var appSettings = configuration.Get<T>();

            services.AddSingleton(appSettings);

            return appSettings;
        }
    }

    public static IConfigurationRoot Configuration(this IConfigurationBuilder configuration) => configuration.AddJsonFile("AppSettings.json", false, true).AddEnvironmentVariables().Build();
}
