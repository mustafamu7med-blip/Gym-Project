using Gym_Project.Repositories.Interfaces;
using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModels.Analytical;

namespace Gym_Project.Services.Classes
{
    public class AnalyticalService : IAnalyticalService
    {
        private readonly IMemberRepository memberRepository;
        private readonly IPlanRepository planRepository;
        private readonly ISessionRepository sessionRepository;
        private readonly IMembershipRepository membershipRepository;
        private readonly ITrainerRepository trainerRepository;

        public AnalyticalService(IMemberRepository memberRepository,
                                 IPlanRepository planRepository,
                                 ISessionRepository sessionRepository,
                                 IMembershipRepository membershipRepository,
                                 ITrainerRepository trainerRepository)
                {
            this.memberRepository = memberRepository;
            this.planRepository = planRepository;
            this.sessionRepository = sessionRepository;
            this.membershipRepository = membershipRepository;
            this.trainerRepository = trainerRepository;
        }
        
        public async Task<AnalyticalViewModel> GetAnalyticalDataAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var plansActive = await planRepository.GetAllAsync(P => P.IsActive, ct);
            return new AnalyticalViewModel
            {
                TotalMember = await memberRepository.CountAsync(null, ct),
                TotalTrainer = await trainerRepository.CountAsync(null, ct),
                Activemembers = await memberRepository
                               .CountAsync(M => M.Memberships.Any(S => S.StartDate <= now && S.EndDate > now)),
                UpcomingSessions = await sessionRepository.CountAsync(S => S.StartDate > now),
                OngoingSessions = await sessionRepository.CountAsync(S => S.StartDate <= now && S.EndDate > now),
                CompletedSessions = await sessionRepository.CountAsync(S => S.EndDate <= now),
                ActivePlans = plansActive.Count()

            };
        }
    }
}
