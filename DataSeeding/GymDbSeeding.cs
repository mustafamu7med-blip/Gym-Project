using Gym_Project.Context;
using Gym_Project.Entites;
using System.Text.Json;

namespace Gym_Project.DataSeeding
{
    public static class GymDbSeeding
    {
        public static async Task SeedAsync(GymDbContext dbContext , string seedPath , CancellationToken ct = default) 
        {
            if (!dbContext.Plans.Any())
            {
            try
            {
                var plans = LoadDataFromJSONFile<Plan>("plans.json", seedPath);

                dbContext.AddRange(plans);
                await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception Message)
            {
                Console.WriteLine(Message);
            }
        
            }
        }

        public static IEnumerable<T> LoadDataFromJSONFile<T>(string fileName , string folderPath)
        {
            var filePath = Path.Combine(folderPath, fileName);

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Seeding Failed");
            }

            var jsonData = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<IEnumerable<T>>(jsonData) ?? [];
        }
    }
}
