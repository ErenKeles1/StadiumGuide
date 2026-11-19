using System;

namespace StadiumGuide.Domain.Common;

public abstract class EnumerationBase
{
    public EnumerationBase(int id, string name)
    {
        Id = id;
        Name = name;
    }
    public int Id { get; protected set; }
    public string Name { get; protected set; } 
    public override string ToString()
    {
        return Name;
    }
}
