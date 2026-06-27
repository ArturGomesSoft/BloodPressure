using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BloodPressure.Infrastructure.Models;
using BloodPressure.Infrastructure.Repositories;

namespace BloodPressure.Infrastructure.Services;

public class BloodPressureService
{
    private readonly IBloodPressureRepository _repository;

    public BloodPressureService(IBloodPressureRepository repository)
    {
        _repository = repository;
    }

    public async Task<BloodPressureReadingEntity> RecordReadingAsync(Guid userId, int systolic, int diastolic, int? pulse, DateTime recordedAt, string? notes = null)
    {
        var reading = new BloodPressureReadingEntity
        {
            UserId = userId,
            Systolic = systolic,
            Diastolic = diastolic,
            Pulse = pulse,
            RecordedAt = recordedAt,
            Notes = notes
        };

        return await _repository.AddAsync(reading);
    }

    public async Task<BloodPressureReadingEntity?> GetReadingAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<List<BloodPressureReadingEntity>> GetUserReadingsAsync(Guid userId)
    {
        var readings = await _repository.GetByUserIdAsync(userId);
        return readings.ToList();
    }

    public async Task<List<BloodPressureReadingEntity>> GetUserReadingsByDateRangeAsync(Guid userId, DateTime startDate, DateTime endDate)
    {
        var readings = await _repository.GetByUserIdAndDateRangeAsync(userId, startDate, endDate);
        return readings.ToList();
    }

    public async Task<BloodPressureReadingEntity> UpdateReadingAsync(int id, int systolic, int diastolic, int? pulse, DateTime recordedAt, string? notes = null)
    {
        var reading = await _repository.GetByIdAsync(id);
        if (reading == null)
            throw new InvalidOperationException($"Reading with ID {id} not found.");

        reading.Systolic = systolic;
        reading.Diastolic = diastolic;
        reading.Pulse = pulse;
        reading.RecordedAt = recordedAt;
        reading.Notes = notes;

        return await _repository.UpdateAsync(reading);
    }

    public async Task DeleteReadingAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }

    // Analytics methods
    public BloodPressureStatistics CalculateStatistics(List<BloodPressureReadingEntity> readings)
    {
        if (readings.Count == 0)
            return new BloodPressureStatistics();

        return new BloodPressureStatistics
        {
            AverageSystolic = (int)readings.Average(r => r.Systolic),
            AverageDiastolic = (int)readings.Average(r => r.Diastolic),
            HighestSystolic = readings.Max(r => r.Systolic),
            LowestSystolic = readings.Min(r => r.Systolic),
            HighestDiastolic = readings.Max(r => r.Diastolic),
            LowestDiastolic = readings.Min(r => r.Diastolic),
            AveragePulse = readings.Where(r => r.Pulse.HasValue).Any() 
                ? (int?)readings.Where(r => r.Pulse.HasValue).Average(r => r.Pulse!.Value) 
                : null,
            ReadingCount = readings.Count
        };
    }

    public string GetBloodPressureCategory(int systolic, int diastolic)
    {
        if (systolic < 120 && diastolic < 80)
            return "Normal";
        if (systolic < 130 && diastolic < 80)
            return "Elevated";
        if (systolic < 140 && diastolic < 90)
            return "Stage 1 Hypertension";
        if (systolic >= 140 || diastolic >= 90)
            return "Stage 2 Hypertension";
        if (systolic > 180 || diastolic > 120)
            return "Hypertensive Crisis";

        return "Unknown";
    }
}

public class BloodPressureStatistics
{
    public int AverageSystolic { get; set; }
    public int AverageDiastolic { get; set; }
    public int HighestSystolic { get; set; }
    public int LowestSystolic { get; set; }
    public int HighestDiastolic { get; set; }
    public int LowestDiastolic { get; set; }
    public int? AveragePulse { get; set; }
    public int ReadingCount { get; set; }
}
