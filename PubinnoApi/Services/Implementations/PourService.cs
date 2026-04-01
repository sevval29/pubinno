using PubinnoApi.Models.Entities;
using PubinnoApi.Models.Requests;
using PubinnoApi.Models.Responses;
using PubinnoApi.Repositories.Interfaces;
using PubinnoApi.Services.Interfaces;

namespace PubinnoApi.Services.Implementations;

public class PourService : IPourService
{
    private readonly IPourRepository _repository;

    public PourService(IPourRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> CreatePourAsync(CreatePourRequest req)
    {
        // Idempotency
        if (await _repository.ExistsAsync(req.EventId))
            return false;

        var pour = new Pour
        {
            EventId = req.EventId,
            DeviceId = req.DeviceId,
            LocationId = req.LocationId,
            ProductId = req.ProductId,
            StartedAt = req.StartedAt,
            EndedAt = req.EndedAt,
            VolumeMl = req.VolumeMl
        };

        await _repository.InsertAsync(pour);
        return true;
    }

    public async Task<TapSummaryResponse> GetSummaryAsync(string deviceId, DateTime from, DateTime to)
    {
        var data = (await _repository.GetPoursAsync(deviceId, from, to)).ToList();

        var byProduct = data
            .GroupBy(x => x.ProductId)
            .Select(g => new ProductSummary
            {
                ProductId = g.Key,
                VolumeMl = g.Sum(x => x.VolumeMl),
                Pours = g.Count()
            })
            .OrderByDescending(x => x.VolumeMl)
            .ToList();

        var byLocation = data
            .GroupBy(x => x.LocationId)
            .Select(g => new LocationSummary
            {
                LocationId = g.Key,
                VolumeMl = g.Sum(x => x.VolumeMl),
                Pours = g.Count()
            })
            .OrderByDescending(x => x.VolumeMl)
            .ToList();

        return new TapSummaryResponse
        {
            DeviceId = deviceId,
            From = from,
            To = to,
            TotalVolumeMl = data.Sum(x => x.VolumeMl),
            TotalPours = data.Count,
            TopProduct = byProduct.FirstOrDefault(),
            TopLocation = byLocation.FirstOrDefault(),
            ByProduct = byProduct,
            ByLocation = byLocation
        };
    }
}