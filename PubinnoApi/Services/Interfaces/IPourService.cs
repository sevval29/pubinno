using PubinnoApi.Models.Requests;
using PubinnoApi.Models.Responses;

namespace PubinnoApi.Services.Interfaces;

public interface IPourService
{
	Task<bool> CreatePourAsync(CreatePourRequest request);
	Task<TapSummaryResponse> GetSummaryAsync(string deviceId, DateTime from, DateTime to);
}