using GymSystem_01.Context;
using GymSystem_01.Entities;
using GymSystem_01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem_01.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
            
        }
        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> expression, CancellationToken ct = default)
        {
            return await _dbContext.Memberships.AnyAsync(expression, ct);
        }
    }
}
