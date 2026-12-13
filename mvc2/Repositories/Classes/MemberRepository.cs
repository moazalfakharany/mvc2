using Microsoft.EntityFrameworkCore;
using mvc2.Context;
using mvc2.Entities;
using mvc2.Repositories.Interface;

namespace mvc2.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext dbcontext;

        public MemberRepository(GymDbContext dbcontext) {
            this.dbcontext = dbcontext;
        }
        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbcontext.Members.AsNoTracking().ToListAsync(ct);     
        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbcontext.Members.FindAsync(id, ct);        }
    }
}
