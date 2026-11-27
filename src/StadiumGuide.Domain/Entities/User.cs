using System;
using StadiumGuide.Domain.Common;
namespace StadiumGuide.Domain.Entities;

public class User: EntityBase
{
    public string FullName { get; private set; }
    public string Email { get; private set; }
    protected User() { } // For EF Core
    public User(string fullname, string email)
    {
        FullName = fullname ;
        Email = email ;
    }
    public List<Photo> Photos {get; set;}
    public List<Review> Reviews {get; set;}

}
