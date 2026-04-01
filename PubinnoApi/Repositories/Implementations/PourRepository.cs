using Dapper;
using Npgsql;


using PubinnoApi.Data;
using PubinnoApi.Models.Entities;
using PubinnoApi.Repositories.Interfaces;

namespace PubinnoApi.Repositories.Implementations;

public class PourRepository : IPourRepository
{
	private readonly AppDbContext _db;

	public PourRepository(AppDbContext db)
	{
		_db = db;
	}

	public async Task<bool> ExistsAsync(Guid eventId)
	{
		using var conn = _db.CreateConnection();
		var count = await conn.ExecuteScalarAsync<int>(
			"SELECT COUNT(1) FROM pours WHERE event_id = @EventId",
			new { EventId = eventId });
		return count > 0;
	}

	public async Task InsertAsync(Pour pour)
	{
		using var conn = _db.CreateConnection();
		var sql = @"
            INSERT INTO pours
            (event_id, device_id, location_id, product_id, started_at, ended_at, volume_ml)
            VALUES
            (@EventId, @DeviceId, @LocationId, @ProductId, @StartedAt, @EndedAt, @VolumeMl)";
		await conn.ExecuteAsync(sql, pour);
	}

	public async Task<IEnumerable<Pour>> GetPoursAsync(string deviceId, DateTime from, DateTime to)
	{
		using var conn = _db.CreateConnection();
		var sql = @"
            SELECT event_id AS EventId,
                   device_id AS DeviceId,
                   location_id AS LocationId,
                   product_id AS ProductId,
                   started_at AS StartedAt,
                   ended_at AS EndedAt,
                   volume_ml AS VolumeMl
            FROM pours
            WHERE device_id = @DeviceId
              AND started_at >= @From
              AND ended_at <= @To";
		return await conn.QueryAsync<Pour>(sql, new { DeviceId = deviceId, From = from, To = to });
	}
}