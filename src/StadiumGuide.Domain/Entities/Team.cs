using System;
using StadiumGuide.Domain.Common;
namespace StadiumGuide.Domain.Entities;

public class Team:EntityBase
{
    public string Name { get; private set; }
    public string City { get; private set; }
    public int? FoundedYear { get; private set; }
    protected Team() { } // For EF Core
    public Team(string name, string city, int? foundedYear)
    {
        Name = name ;
        City = city ;
        FoundedYear = foundedYear;
    }
}
