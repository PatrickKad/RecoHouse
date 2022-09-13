using RecoHouse.Entities;

namespace RecoHouse.Repositories.Interfaces
{
    public interface IInterestedRepo : IRepository<Interested>
    {
        void AddInterested(Interested interested);
    }
}
