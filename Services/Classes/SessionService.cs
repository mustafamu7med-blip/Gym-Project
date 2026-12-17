using AutoMapper;
using Gym_Project.Entites;
using Gym_Project.Repositories.Interfaces;
using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModels.Session;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Gym_Project.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository sessionRepo;
        private readonly IMapper mapper;
        private readonly ITrainerRepository trainerRepo;

        private static bool IsUpcoming(Session session) => session.StartDate > DateTime.Now;

        public SessionService(ISessionRepository sessionRepo , IMapper mapper ,ITrainerRepository trainerRepo)
        {
            this.sessionRepo = sessionRepo;
            this.mapper = mapper;
            this.trainerRepo = trainerRepo;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct)
        {
            var sessions = await sessionRepo.GetAllTrainerAsync(null, ct);

            var sessionVM = mapper.Map<IEnumerable<SessionViewModel>>(sessions);
            return sessionVM;
        }
        public async Task<SessionViewModel> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetSessionWithTrainerByIdAsync(id, ct);
            if (session == null) return null;

            var sessionVM = mapper.Map<SessionViewModel>(session);
            return sessionVM;
        }
        public async Task<bool> AddAsync(CreateSessionViewModel create, CancellationToken ct = default)
        {
            if (create.StartDate <= DateTime.Now)
            {
                return false;
            }
            if (create.StartDate >= create.EndDate)
            {
                return false;
            }
            if (create.Capacity < 1 || create.Capacity > 25)
            {
                return false;
            }
            var trainer = await trainerRepo.AnyAsync(T => T.Id == create.TrainerId, ct);
            if (!trainer)
            {
                return false;
            }

            var sessionVM = mapper.Map<Session>(create);
            return await sessionRepo.AddAsync(sessionVM, ct) > 0;

          
        }
        public async Task<UpdateSessionViewModel> GetSessionToUpdate(int id, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetByIdAsync(id, ct);
            if (session is null || !IsUpcoming(session)) return null;

            var sessionVM = mapper.Map<UpdateSessionViewModel>(session);
            return sessionVM;
        }
        public async Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel updateSession, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetByIdAsync(id, ct);
            if (session is null || !IsUpcoming(session)) return false;

            mapper.Map(updateSession, session);
            return await sessionRepo.UpdateAsync(ct) > 0;
        }
        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetByIdAsync(id, ct);
            if (session is null) return false;

            var now = DateTime.Now;

            if (session.StartDate <= now)
                return false;

            var result = await sessionRepo.DeleteAsync(session, ct) > 0;
            return result;
        }
        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainerForDropDownAsync(CancellationToken ct = default)
        {
            var trainers = await trainerRepo.GetAllAysnc(ct);
            return mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);
        }

    }
}
