using RecoHouse.ServiceInstallers;

namespace RecoHouse.Configurations
{
    public static class ConfigureServices
    {
        /// <summary>
        /// This code should be run only once at the startup
        /// </summary>
        /// <param name="services"></param>
        public static void InstallRequiredServices(this IServiceCollection services)
        {
            var requiredServices = typeof(Program).Assembly.ExportedTypes
               .Where(x => typeof(IServiceInstaller).IsAssignableFrom(x) && !x.IsInterface && !x.IsAbstract)
               .Select(Activator.CreateInstance)
               .Cast<IServiceInstaller>()
               .ToList();

            requiredServices.ForEach(service => service.InstallRequiredServices(services));
        }
    }
}
