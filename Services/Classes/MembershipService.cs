using AutoMapper;
using Gym_Project.Entites;
using Gym_Project.Repositories.Classes;
using Gym_Project.Repositories.Interfaces;
using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModels.Membership;

namespace Gym_Project.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository memberShipRepo;
        private readonly IMapper mapper;
        private readonly IGenericRepository<Member> memberRepo;
        private readonly IPlanRepository planRepo;

        public MembershipService(IMembershipRepository memberShipRepo, IMapper mapper , IGenericRepository<Member> memberRepo , IPlanRepository planRepo)
        {
            this.memberShipRepo = memberShipRepo;
            this.mapper = mapper;
            this.memberRepo = memberRepo;
            this.planRepo = planRepo;
        }

        public async Task<bool> CancelMembershipAsync(int membershipId, CancellationToken ct = default)
        {
            var membership = await memberShipRepo.GetFirstOrDefault(M => M.Id == membershipId && M.EndDate > DateTime.Now, ct);

            if (membership is null) return false;
            
            if(membership.StartDate > DateTime.Now)
            {
                return await memberShipRepo.DeleteAsync(membership, ct) > 0;
            }
            else
            {
                membership.EndDate = DateTime.Now;
                membership.UpdatedAt = DateTime.Now;
                return await memberShipRepo.UpdateAsync(ct) > 0;
            }
        }
        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel createMembership, CancellationToken ct = default)
        {
            if (!await memberRepo.AnyAsync(M => M.Id == createMembership.MemberId, ct)) return false;

            var plan = await planRepo.GetPlanByIdAsync(createMembership.PlanId, ct);
            if (plan is null || !plan.IsActive) return false;

            var startDate = createMembership.StartDate ?? DateTime.Now;
            if (startDate.Date < DateTime.Now.Date)
                return false;

            var LatestEndDate = await memberShipRepo.GetLatestEndDateAsync(createMembership.MemberId, DateTime.Now);
            if (LatestEndDate.HasValue && startDate < LatestEndDate.Value)
                startDate = LatestEndDate.Value;

            var membership = new Membership()
            {
                MemberId = createMembership.MemberId,
                PlanId = createMembership.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };

            return await memberShipRepo.AddAsync(membership, ct) > 0;
        }
        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken ct = default)
        {
            var memberships = await memberShipRepo.GetAllMembershipsWithMemberAndPlansAsync(exp: null, ct: ct);

            var membershipVM = mapper.Map<IEnumerable<MembershipViewModel>>(memberships);

            return membershipVM;
        }
        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var member = await memberRepo.GetAllAysnc(ct);
            return mapper.Map<IEnumerable<MemberSelectListViewModel>>(member); 
        }
        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plan = await planRepo.GetAllAsync(P => P.IsActive == true, ct);
            return mapper.Map<IEnumerable<PlanSelectListViewModel>>(plan);
        }
    }
}
