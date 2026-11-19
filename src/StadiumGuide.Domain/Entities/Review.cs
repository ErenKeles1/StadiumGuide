using System;
using StadiumGuide.Domain.Common;
using StadiumGuide.Domain.ValueObjects;
namespace StadiumGuide.Domain.Entities;

public class Review : EntityBase
{
    public Guid UserId { get; private set; }
    public Guid StadiumId { get; private set; }
    public string Text { get; private set; }
    public ReviewScores Scores { get; private set; }
    public DateTime CreatedAt { get; private set; }
    protected Review() { } // For EF Core
    public Review(Guid userId, Guid stadiumId, string text, ReviewScores scores)
    {
        UserId = userId;
        StadiumId = stadiumId;
        Text = text;
        Scores = scores;
        CreatedAt = DateTime.UtcNow;
    }
}
