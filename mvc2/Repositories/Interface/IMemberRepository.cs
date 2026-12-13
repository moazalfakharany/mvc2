using mvc2.Entities;

namespace mvc2.Repositories.Interface
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>>GetAllAsync(CancellationToken ct=default);
        Task<Member?>GetByIdAsync(int id,CancellationToken ct=default);
    }
}
