using GymG01.ViewModels.Member;

namespace GymG01.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetalisViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);
    }
}
