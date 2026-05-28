using DbFirst.Data;
using DbFirst.DTOs;
using DbFirst.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace DbFirst.Services;

public class DbService : IDbService
{
    private readonly DbfirstContext _context;
    public DbService(DbfirstContext context)
    {
        _context = context;
    }
    
    public async Task<List<PatientDto>> GetPatients(string? search = null)
    {
        var pattern = $"%{search?.Trim()}%";

        var res = await _context.Patients
            .Where(p => string.IsNullOrWhiteSpace(search) ||
                        EF.Functions.Like(p.FirstName, pattern) ||
                        EF.Functions.Like(p.LastName, pattern))
            .OrderBy(p => p.LastName).ThenBy(p => p.FirstName)
            .Select(p => new PatientDto {
                Pesel = p.Pesel,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Age = p.Age,
                Sex = p.Sex.ToString(),
                Admissions = p.Admissions.Select(a => new AdmissionDto {
                    Id = a.Id,
                    AdmissionDate = a.AdmissionDate,
                    DischargeDate = a.DischargeDate,
                    Ward = new WardDto {
                        Id = a.Ward.Id,
                        Name = a.Ward.Name,
                        Description = a.Ward.Description
                    }
                }).ToList(),
                BedAssignments = p.BedAssignments.Select(b => new BedAssignmentDto {
                    Id = b.Id,
                    From = b.From,
                    To = b.To,
                    Bed = new BedDto {
                        Id = b.Bed.Id,
                        BedType = new BedTypeDto {
                            Id = b.Bed.BedType.Id,
                            Name = b.Bed.BedType.Name,
                            Description = b.Bed.BedType.Description
                        },
                        Room = new RoomDto {
                            Id = b.Bed.Room.Id,
                            HasTv = b.Bed.Room.HasTv,
                            Ward = new WardDto {
                                Id = b.Bed.Room.Ward.Id,
                                Name = b.Bed.Room.Ward.Name,
                                Description = b.Bed.Room.Ward.Description
                            }
                        }
                    }
                }).ToList()
            })
            .ToListAsync();

        if (res == null)
            throw new NotFoundException();
        
        return res;
    }
}
