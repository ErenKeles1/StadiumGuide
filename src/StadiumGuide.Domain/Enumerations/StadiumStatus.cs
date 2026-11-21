using System;
using StadiumGuide.Domain.Common;
namespace StadiumGuide.Domain.Enumerations;

public sealed class StadiumStatus : EnumerationBase
{
    public StadiumStatus(int id, string name) : base(id, name){}
    public static readonly StadiumStatus Active = new (1,"Active");
    public static readonly StadiumStatus UnderConstruction = new (2,"Under Construction");
    public static readonly StadiumStatus Closed = new (3,"Closed"); 
    public static readonly StadiumStatus Demolished = new (4,"Demolished");
    public static IEnumerable<StadiumStatus> List() => [Active, UnderConstruction, Closed, Demolished];
    public static StadiumStatus FromId(int id)
    {
        return List().FirstOrDefault(c=>c.Id==id) ?? throw new ArgumentOutOfRangeException(nameof(id));

    }
    public static StadiumStatus FromName(string name)
    {
        return List()
            .FirstOrDefault(c=>c.Name.Equals(name,StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException($"Invalid name: {name}");
    }
    
}
