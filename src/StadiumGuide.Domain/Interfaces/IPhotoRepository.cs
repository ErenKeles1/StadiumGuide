using System;
using StadiumGuide.Domain.Entities;

namespace StadiumGuide.Domain.Interfaces;

public interface IPhotoRepository
{
    Task AddAsync(Photo photo);
    Task<Photo?> GetByIdAsync(Guid id);
    Task DeleteAsync(Guid id);
    Task<IEnumerable<Photo>> GetByStadiumIdAsync(Guid stadiumId);
    Task<IEnumerable<Photo>> GetByUserIdAsync(Guid userId);
}
