using System;
using StadiumGuide.Domain.Common;
namespace StadiumGuide.Domain.Enumerations;

public sealed class SurfaceType : EnumerationBase
{
    public SurfaceType(int id, string name) : base(id,name){}
    public static readonly SurfaceType NaturalGrass = new (1,"Natural Grass");
    public static readonly SurfaceType Artificial= new (2,"Artificial");
    public static readonly SurfaceType Hybrid = new (3,"Hybrid");
    public static IEnumerable<SurfaceType> List() => [NaturalGrass, Artificial, Hybrid];
    public static SurfaceType FromId(int id)
    {
        return List().FirstOrDefault(c=>c.Id == id)?? throw new ArgumentOutOfRangeException(nameof(id));
    }
    public static SurfaceType FromName(string name)
    {
        return List()
            .FirstOrDefault(c=>c.Name.Equals(name,StringComparison.OrdinalIgnoreCase))
        ?? throw new ArgumentException($"Invalid name: {name}");
    }
}
