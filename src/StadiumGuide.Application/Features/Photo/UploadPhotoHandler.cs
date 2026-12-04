using System;
using StadiumGuide.Application.Common;
using StadiumGuide.Application.Dtos;
using StadiumGuide.Domain.Interfaces;
using StadiumGuide.Domain.ValueObjects;

namespace StadiumGuide.Application.Features.Photo;

public class UploadPhotoHandler
{
    private readonly IPhotoStorageService _storageService;
    private readonly IPhotoRepository _repository;
    public UploadPhotoHandler( IPhotoRepository repository,IPhotoStorageService storageService)
    {
        _repository = repository;
        _storageService = storageService;
    }
    public async Task<Result<Guid>> HandleAsync(PhotoDto dto,Stream content)
    {
        if(content== null|| content.Length == 0)
        {
            return Result<Guid>.Fail("Photo content is empty.");
        }
        var savedPath = await _storageService.SaveAsync(content,dto.FileName);
        var metaData = new PhotoMetadata(
            "Unknown", 
            dto.UploadedAt
        );
        var photo = new Domain.Entities.Photo(dto.UserId,dto.StadiumId,savedPath,metaData);
        await _repository.AddAsync(photo);
        return Result<Guid>.Ok(photo.Id);
    }
}
