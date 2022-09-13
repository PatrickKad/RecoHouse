using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RecoHouse.Data;
using RecoHouse.Entities;
using RecoHouse.Repositories.Interfaces;

namespace RecoHouse.Repositories
{
    public class InterestedRepo : Repository<Interested>, IInterestedRepo
    {
        public InterestedRepo(ApplicationDbContext context) : base(context)
        {
        }

        public void AddInterested(Interested interested)
        {
            Insert(interested);
            Context.SaveChanges();
        }
    }
}
