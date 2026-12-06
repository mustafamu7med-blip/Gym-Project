using Gym_Project.Repositories.Interfaces;
using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModels.Member;

namespace Gym_Project.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberRepo;

        public MemberService(IMemberRepository memberRepo)
        {
            this.memberRepo = memberRepo;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAysnc(ct);

            var memberVM = members.Select(m => new MemberViewModel()
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString()
            });

            return memberVM;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);
            if(member == null)
            {
                return null;
            }
            var memberVM = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DOB.ToString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.Country}"
            };
            return memberVM;
        }
    }
}
