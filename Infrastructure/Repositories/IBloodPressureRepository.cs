using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BloodPressure.Infrastructure.Models;

namespace BloodPressure.Infrastructure.Repositories;

public interface IBloodPressureRepository
{
    Task<BloodPressureReadingEntity> AddAsync(BloodPressureReadingEntity reading);
    Task<BloodPressureReadingEntity?> GetByIdAsync(int id);
    Task<IEnumerable<BloodPressureReadingEntity>> GetByUserIdAsync(Guid userId);
    Task<IEnumerable<BloodPressureReadingEntity>> GetByUserIdAndDateRangeAsync(Guid userId, DateTime startDate, DateTime endDate);
    Task<BloodPressureReadingEntity> UpdateAsync(BloodPressureReadingEntity reading);
    Task DeleteAsync(int id);
    Task<int> SaveChangesAsync();
}
