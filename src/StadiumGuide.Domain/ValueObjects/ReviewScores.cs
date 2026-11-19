using System;

namespace StadiumGuide.Domain.ValueObjects;

public record ReviewScores(Rating Atmosphere,Rating Transport,Rating View,Rating Facilities)
{
    public double OverallScore => (Atmosphere.Value + Transport.Value + View.Value + Facilities.Value) / 4.0;
}
