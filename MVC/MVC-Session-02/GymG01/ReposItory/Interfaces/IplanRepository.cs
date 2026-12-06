using GymG01.Repositories.Classes;

namespace GymG01.ReposItory.Interfaces
{
    public class IplanRepository
    {
        internal async Task<string?> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public static implicit operator IplanRepository(PlanRepository v)
        {
            throw new NotImplementedException();
        }
    }
}
