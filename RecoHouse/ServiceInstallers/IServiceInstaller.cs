namespace RecoHouse.ServiceInstallers
{
    public interface IServiceInstaller
    {
        void InstallRequiredServices(IServiceCollection services);
    }
}
