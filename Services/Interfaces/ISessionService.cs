using Gym_Project.ViewModels.Session;

namespace Gym_Project.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);
        Task<SessionViewModel> GetSessionDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> AddAsync(CreateSessionViewModel create, CancellationToken ct = default);
        Task<IEnumerable<TrainerSelectViewModel>> GetTrainerForDropDownAsync(CancellationToken ct = default);
        Task<UpdateSessionViewModel> GetSessionToUpdate(int id, CancellationToken ct = default);
        Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel updateSession , CancellationToken ct = default);
        Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default);
    }
}
