using System;
using StadiumGuide.Domain.Common;
namespace StadiumGuide.Domain.Enumerations;

public sealed class PhotoCategory : EnumerationBase
{
    public static readonly PhotoCategory Exterior = new(1,"Exterior");
    public static readonly PhotoCategory Interior = new(2,"Interior");
    public static readonly PhotoCategory Pitch = new(3,"Pitch");
    public static readonly PhotoCategory Stands = new(4,"Stands");
    public static readonly PhotoCategory MatchDay = new(5,"Match Day");
    private PhotoCategory(int id, string name) : base(id, name) { }
    public static IEnumerable<PhotoCategory> List() =>[Exterior, Interior, Pitch, Stands, MatchDay];
    public static PhotoCategory FromId(int id) =>
        List().FirstOrDefault(x=>x.Id == id) 
            ?? throw new ArgumentOutOfRangeException(nameof(id));
}
