using System;
using StadiumGuide.Domain.Entities;
namespace StadiumGuide.Domain.Interfaces;

public interface IStadiumRepository
{
    Task AddAsync(Stadium stadium);
    Task UpdateAsync(Stadium stadium);
    Task DeleteAsync(Guid id);
    Task<Stadium?> GetByIdAsync(Guid id);
    Task<IEnumerable<Stadium>> GetAllAsync();
}
