namespace PubinnoApi.Models.Responses;

public class TapSummaryResponse
{
	public string DeviceId { get; set; }
	public DateTime From { get; set; }
	public DateTime To { get; set; }
	public int TotalVolumeMl { get; set; }
	public int TotalPours { get; set; }

	public object TopProduct { get; set; }
	public object TopLocation { get; set; }

	public List<ProductSummary> ByProduct { get; set; }
	public List<LocationSummary> ByLocation { get; set; }
}

public class ProductSummary
{
	public string ProductId { get; set; }
	public int VolumeMl { get; set; }
	public int Pours { get; set; }
}

public class LocationSummary
{
	public string LocationId { get; set; }
	public int VolumeMl { get; set; }
	public int Pours { get; set; }
}