using DbFirst.DTOs;

namespace DbFirst.Services;

public interface IDbService
{
    Task<List<PatientDto>> GetPatients(string? search = null);
}