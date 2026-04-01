using PubinnoApi.Models.Entities;
using PubinnoApi.Models.Requests;

namespace PubinnoApi.Repositories.Interfaces;

public interface IPourRepository
{
    Task<bool> ExistsAsync(Guid eventId);
    Task InsertAsync(Pour pour);
    Task<IEnumerable<Pour>> GetPoursAsync(string deviceId, DateTime from, DateTime to);
}