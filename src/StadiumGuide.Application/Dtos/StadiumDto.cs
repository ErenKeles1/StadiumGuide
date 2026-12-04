using System;
using StadiumGuide.Domain.Enumerations;

namespace StadiumGuide.Application.Dtos;

public record StadiumDto(Guid Id,string Name, int CountryId, string City,double Latitude,double Longitude,int Capacity,int OpenedYear,string Surface,string Status);