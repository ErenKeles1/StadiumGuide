using System;
using StadiumGuide.Application.Dtos;

namespace StadiumGuide.Application.Contracts;

public interface IPhotoService
{
    Task UploadAsync(PhotoDto dto, Stream fileContent);
    Task<Guid> DeleteAsync(Guid photoId);
}
