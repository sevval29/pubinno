using PubinnoApi.Constants;
using PubinnoApi.Models.Requests;

namespace PubinnoApi.Validators;

public static class CreatePourValidator
{
    public static bool Validate(CreatePourRequest req, out string error)
    {
        if (!StaticData.ProductIds.Contains(req.ProductId))
        {
            error = "Invalid productId";
            return false;
        }
        if (string.IsNullOrEmpty(req.LocationId))
        {
            error = "locationId is required";
            return false;
        }

        if (!StaticData.LocationIds.Contains(req.LocationId))
        {
            error = "Invalid locationId";
            return false;
        }

        if (!StaticData.Volumes.Contains(req.VolumeMl))
        {
            error = "Invalid volume";
            return false;
        }

        if (req.EndedAt < req.StartedAt)
        {
            error = "Invalid time";
            return false;
        }

        error = null;
        return true;
    }
}