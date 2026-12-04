using System;
using StadiumGuide.Application.Common;
using StadiumGuide.Application.Dtos;
using StadiumGuide.Domain.Interfaces;

namespace StadiumGuide.Application.Features.Stadium;

public class GetAllStadiumsHandler
{
    private readonly IStadiumRepository _repository;
    public GetAllStadiumsHandler(IStadiumRepository repository)
    {
        _repository = repository;
    }
    public async Task<Result<IEnumerable<StadiumDto>>> HandleAsync()
    {
        var stadiums = await _repository.GetAllAsync();
        if(!stadiums.Any())
        {
            return Result<IEnumerable<StadiumDto>>.Fail("No stadiums found.");
        }
        var dtos= stadiums.Select(l=> new StadiumDto(
            l.Id,
            l.Name,
            l.CountryId,
            l.City,
            l.Location.Latitude,
            l.Location.Longitude,
            l.Capacity,
            l.OpenedYear,
            l.Surface.Name,
            l.Status.Name
        ));
        return Result<IEnumerable<StadiumDto>>.Ok(dtos);
    }
}
