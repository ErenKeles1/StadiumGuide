using System;
using StadiumGuide.Domain.Common;
namespace StadiumGuide.Domain.Entities;

public class StadiumTeam : EntityBase
{
    public Guid StadiumId { get; private set; }
    public Guid TeamId { get; private set; }
    public bool IsPrimary{ get; private set; }//Bu stadyum takımın ana stadyumu mu?
    public int? FromYear { get; private set; }//Kullanmaya başladığı yıl
    public int? ToYear { get; private set; }//Bıraktığı yıl boşsa hala kullanıyor demektir.
    protected StadiumTeam() { } // For EF Core
    public StadiumTeam(Guid teamId,Guid stadiumId , bool isPrimary, int? fromYear, int? toYear)
    {
        TeamId = teamId;
        StadiumId = stadiumId;
        IsPrimary = isPrimary;
        FromYear = fromYear;
        ToYear = toYear;
    }
}
