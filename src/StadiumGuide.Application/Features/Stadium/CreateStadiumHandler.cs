using System;
using StadiumGuide.Application.Common;
using StadiumGuide.Application.Dtos;
using StadiumGuide.Domain.Countries;
using StadiumGuide.Domain.Enumerations;
using StadiumGuide.Domain.Interfaces;
using StadiumGuide.Domain.ValueObjects;

namespace StadiumGuide.Application.Features.Stadium;

public class CreateStadiumHandler
{
    private readonly IStadiumRepository _repository;
    private readonly ICountryRegister   _countryRegister;
    public CreateStadiumHandler(IStadiumRepository repository, ICountryRegister countryRegister)
    {
        _repository = repository;
        _countryRegister = countryRegister;
    }
    public async Task<Result<Guid>> HandleAsync(StadiumDto dto)
    {
       if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return Result<Guid>.Fail("Stadium name is required.");
        }
        Country? country;
        try
        {
            country = _countryRegister.GetById(dto.CountryId);
        }
        catch(Exception ex)
        {
            return Result<Guid>.Fail($"Invalid country Id: {dto.CountryId},{ex.Message}"); 
        }
        SurfaceType? surface;
        try
        {
             surface = SurfaceType.FromName(dto.Surface);
        }
        catch(Exception ex)
        {
            return Result<Guid>.Fail($"Invalid surface type: {dto.Surface},{ex.Message}"); 
        }
        var location = new Coordinates(dto.Latitude, dto.Longitude);
        var stadium = new Domain.Entities.Stadium(dto.Name,dto.City, country,  location, dto.Capacity, dto.OpenedYear, surface);
        await _repository.AddAsync(stadium);
        return Result<Guid>.Ok(stadium.Id);
    }
}
