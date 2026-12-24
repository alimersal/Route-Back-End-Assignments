using GymG01.Entities;
using GymG01.Repositories.Interfaces;
using GymG01.Services.Interfaces;
using GymG01.ViewModels.Member;

namespace GymG01.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberRepo;

        // Inject the Repository From the Container
        public MemberService(IMemberRepository memberRepo)
        {
            this.memberRepo = memberRepo;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAsync(ct);

            // Member -> MemberViewModel
            var memberVM = members.Select(M => new MemberViewModel
            {
                Id = M.Id,
                Name = M.Name,
                Email = M.Email,
                Phone = M.Phone,
                Gender = M.Gender.ToString()
            });
            return memberVM;
        }

        public async Task<MemberDetalisViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);
            
            if (member is null)
                return null;

            // Member -> MemberDetalisViewModel
            var memberDetailsVM = new MemberDetalisViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth,
                Photo = member.Photo,
                JoinDate = member.CreatedAt, // CreatedAt is mapped to JoinDate column
                Address = $"{member.Address.Street}, Building {member.Address.BuildingNumber}, {member.Address.Country}"
            };

            return memberDetailsVM;
        }
    }
}
