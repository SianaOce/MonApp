using MonApp.Core.Models;

namespace MonApp.Core.Repositories;

public interface ITeamScheduleRepository
{
    Task<IReadOnlyList<TeamSchedule>> GetAllAsync();
    Task<TeamSchedule?> GetByIdAsync(int id);
    Task AddAsync(TeamSchedule teamSchedule);
    Task UpdateAsync(TeamSchedule teamSchedule);
    Task<bool> DeleteAsync(int id);
}
