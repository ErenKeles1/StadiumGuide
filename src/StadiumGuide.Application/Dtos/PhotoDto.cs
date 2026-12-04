using System;

namespace StadiumGuide.Application.Dtos;

public record PhotoDto(Guid Id,string FileName,DateTime UploadedAt,Guid UserId, Guid StadiumId);

