using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BloodPressure.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace BloodPressure.Infrastructure.Repositories;

public class BloodPressureRepository : IBloodPressureRepository
{
    private readonly BloodPressureContext _context;

    public BloodPressureRepository(BloodPressureContext context)
    {
        _context = context;
    }

    public async Task<BloodPressureReadingEntity> AddAsync(BloodPressureReadingEntity reading)
    {
        reading.CreatedAt = DateTime.UtcNow;
        _context.BloodPressureReadings.Add(reading);
        await _context.SaveChangesAsync();
        return reading;
    }

    public async Task<BloodPressureReadingEntity?> GetByIdAsync(int id)
    {
        return await _context.BloodPressureReadings
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<IEnumerable<BloodPressureReadingEntity>> GetByUserIdAsync(Guid userId)
    {
        return await _context.BloodPressureReadings
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.RecordedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<BloodPressureReadingEntity>> GetByUserIdAndDateRangeAsync(Guid userId, DateTime startDate, DateTime endDate)
    {
        return await _context.BloodPressureReadings
            .Where(r => r.UserId == userId && r.RecordedAt >= startDate && r.RecordedAt <= endDate)
            .OrderByDescending(r => r.RecordedAt)
            .ToListAsync();
    }

    public async Task<BloodPressureReadingEntity> UpdateAsync(BloodPressureReadingEntity reading)
    {
        reading.UpdatedAt = DateTime.UtcNow;
        _context.BloodPressureReadings.Update(reading);
        await _context.SaveChangesAsync();
        return reading;
    }

    public async Task DeleteAsync(int id)
    {
        var reading = await _context.BloodPressureReadings.FirstOrDefaultAsync(r => r.Id == id);
        if (reading != null)
        {
            _context.BloodPressureReadings.Remove(reading);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
