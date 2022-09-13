using Microsoft.EntityFrameworkCore;
using RecoHouse.Data;
using RecoHouse.Entities;

namespace RecoHouse.Repositories.Interfaces
{
    public class GetInTouchRepo : Repository<GetInTouch>, IGetInTouchRepo
    {
        public GetInTouchRepo(ApplicationDbContext context) : base(context)
        {
        }

        public void AddMessage(GetInTouch dto)
        {
            Insert(dto);
            Context.SaveChanges();
        }
    }
}
