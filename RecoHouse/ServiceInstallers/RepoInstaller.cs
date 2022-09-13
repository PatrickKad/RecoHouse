using RecoHouse.Repositories;
using RecoHouse.Repositories.Interfaces;
using RecoHouse.Services;
using RecoHouse.Services.Interfaces;

namespace RecoHouse.ServiceInstallers
{
    public class RepoInstaller : IServiceInstaller
    {
        public void InstallRequiredServices(IServiceCollection services)
        {
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IInterestedRepo, InterestedRepo>();
            services.AddScoped<IProductSaleRepo, ProductSaleRepo>();
            services.AddScoped<IGetInTouchRepo, GetInTouchRepo>();
        }
    }
}
