using System;
using StadiumGuide.Domain.Common;
using StadiumGuide.Domain.ValueObjects;
using StadiumGuide.Domain.Enumerations;
namespace StadiumGuide.Domain.Entities;

public class Stadium : EntityBase
{
    public string Name { get; private set; }
    public string City { get; private set; }
    public string Country { get; private set; }
    public int Capacity { get; private set; }
    public int OpenedYear { get; private set; }
    public StadiumStatus Status { get; private set; } = StadiumStatus.Active;
    public SurfaceType Surface { get; private set; } 
    public Coordinates Location { get; private set; }
    public List<Photo> Photos { get;}=[];
    protected Stadium() { } // For EF Core
    public Stadium(string name, string city, string country, Coordinates location)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        
        Location = location;
    }
}
