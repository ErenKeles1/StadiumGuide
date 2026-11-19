using System;
using StadiumGuide.Domain.Common;
using StadiumGuide.Domain.ValueObjects;
namespace StadiumGuide.Domain.Entities;

public class Photo : EntityBase
{
    public Guid StadiumId { get; private set; }
    public Guid UserId { get; private set; }
    public string FileName { get; private set; }
    public DateTime UploadDate { get; private set; }
    public PhotoMetadata Metadata { get; private set; }
    protected Photo() { } // For EF Core
    public Photo(Guid userId, Guid stadiumId, string fileName, PhotoMetadata metadata)
    {
        UserId = userId;
        StadiumId = stadiumId;
        FileName = fileName ;
        Metadata = metadata ;
        UploadDate = DateTime.UtcNow;
    }
}
