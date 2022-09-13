using RecoHouse.Entities;

namespace RecoHouse.Repositories.Interfaces
{
    public interface IGetInTouchRepo : IRepository<GetInTouch>
    {
        void AddMessage(GetInTouch dto);
    }
}
