using System;
using StadiumGuide.Application.Dtos;

namespace StadiumGuide.Application.Contracts;

public interface IStadiumService
{
    Task <IEnumerable<StadiumDto>> GetAllAsync();
    Task <StadiumDto?> GetByIdAsync(Guid id);
    Task <Guid> CreateAsync(StadiumDto dto);
    Task UpdateAsync(StadiumDto dto);
    Task DeleteAsync(Guid id);
}
