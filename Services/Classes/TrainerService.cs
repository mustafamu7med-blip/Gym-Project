using AutoMapper;
using Gym_Project.Entites;
using Gym_Project.Repositories.Interfaces;
using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModels.Trainer;

namespace Gym_Project.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository trainerRepo;
        private readonly IMapper mapper;
        private readonly ISessionRepository sessionRepo;

        public TrainerService(ITrainerRepository trainerRepo , IMapper mapper , ISessionRepository sessionRepo )
        {
            this.trainerRepo = trainerRepo;
            this.mapper = mapper;
            this.sessionRepo = sessionRepo;
        }

        public async Task<bool> AddAsync(CreateTrainerViewModel createTrainer, CancellationToken ct = default)
        {
            if (await trainerRepo.CheckEmailAndPhoneAsync(E => E.Email == createTrainer.Email))
                return false;
            if (await trainerRepo.CheckEmailAndPhoneAsync(E => E.Phone == createTrainer.Phone))
                return false;
            var trainer = mapper.Map<Trainer>(createTrainer);

            var result = await trainerRepo.AddAsync(trainer, ct) > 0;
            return result;
        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var result = await trainerRepo.GetByIdAsync(id, ct);
            if (result is null) return false;

            var flag = await sessionRepo.AnyAsync(E => E.TrainerId == id, ct);
            if (flag) return false;
            return await trainerRepo.DeleteAsync(result , ct) > 0;
            
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainerAsync(CancellationToken ct = default)
        {
            var trainers = await trainerRepo.GetTrainerAsync(ct);

            var trainerVM = mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
            return trainerVM;
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetByIdAsync(id, ct);
            if (trainer is null) return null;

            var trainerVM = mapper.Map<TrainerViewModel>(trainer);
            return trainerVM;
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetByIdAsync(id, ct);
            if (trainer is null) return null;

            var result = mapper.Map<TrainerToUpdateViewModel>(trainer);
            return result;


        }

        public async Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel trainerToUpdate, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetByIdAsync(id, ct);
            if (trainer is null)
                return false;

            if (await trainerRepo.CheckEmailAndPhoneAsync(E => E.Email == trainerToUpdate.Email && E.Id != id))
                return false;
            if (await trainerRepo.CheckEmailAndPhoneAsync(E => E.Phone == trainerToUpdate.Phone && E.Id != id))
                return false;

            mapper.Map(trainerToUpdate, trainer);

            return await trainerRepo.UpdateAsync(ct) > 0;
        }
    }
}
