using System;
using StadiumGuide.Domain.Common;
using StadiumGuide.Domain.ValueObjects;
namespace StadiumGuide.Domain.Entities;

public class Stadium : EntityBase
{
    public string Name { get; private set; }
    public string City { get; private set; }
    
    public Coordinates Location { get; private set; }
    public List<Photo> Photos { get;}=[];
    protected Stadium() { } // For EF Core
    public Stadium(string name, string city,  Coordinates location)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        City = city ?? throw new ArgumentNullException(nameof(city));
        Location = location;
    }
}
