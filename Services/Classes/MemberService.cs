using AutoMapper;
using Gym_Project.Entites;
using Gym_Project.Repositories.Interfaces;
using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModels.Member;

namespace Gym_Project.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberRepo;
        private readonly IMapper mapper;
        private readonly IGenericRepository<Membership> membershipRepo;
        private readonly IAttachmentService attachmentService;

        public MemberService(IMemberRepository memberRepo , IMapper mapper , IGenericRepository<Membership> membershipRepo ,IAttachmentService attachmentService)
        {
            this.memberRepo = memberRepo;
            this.mapper = mapper;
            this.membershipRepo = membershipRepo;
            this.attachmentService = attachmentService;
        }


        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAysnc(ct);

            var memberVM = mapper.Map<IEnumerable<MemberViewModel>>(members);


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
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.Country}",
               
            };
            return memberVM;
        }
        public async Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (await memberRepo.AnyAsync(m => m.Email == createMember.Email))
                return false;
            if (await memberRepo.AnyAsync(m => m.Phone == createMember.Phone))
                return false;

            using var stream = createMember.PhotoFile.OpenReadStream();

            var photo = await attachmentService.UploadAsync(stream, createMember.PhotoFile.FileName, "MemberPhoto");

            var member = mapper.Map<Member>(createMember);
            member.Photo = photo;

            var result = await memberRepo.AddAsync(member, ct) > 0;

            if (result == false)
            {
                attachmentService.Delete(member.Photo, "MemberPhoto");
            }

            return result;
        }
        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(m => m.Id == id, ct);
            if (member is null) return null;
            
            var memberVM = mapper.Map<UpdateMemberViewModel>(member);
            return memberVM;
        }
        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(m => m.Id == id, ct);
            if(member is null) return false;

            if(await memberRepo.AnyAsync(m => m.Email == updateMember.Email && m.Id != id))
                return false;
            if(await memberRepo.AnyAsync(m => m.Phone == updateMember.Phone && m.Id != id))
                return false;

            mapper.Map(updateMember, member);

            return await memberRepo.UpdateAsync(ct) > 0;
        }
        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(m => m.Id == id, ct);
            if (member is null) return false;

            var flag = await membershipRepo.AnyAsync(m => m.MemberId == id && m.EndDate > DateTime.Now ,ct);
            if (flag) return false;

            var result = await memberRepo.DeleteAsync(member, ct) > 0;
            if (result)
            {
                attachmentService.Delete(member.Photo, "MemberPhoto");
            }
            return result;
        }
        public async Task<string?> GetPhotoMemberAsync(int memberId, CancellationToken ct = default)
        {
            return await memberRepo.GetPhotoAsync(memberId, ct);
        }
    }
}
