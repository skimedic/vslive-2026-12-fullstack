// Copyright Information
// ==================================
// AutoLot - AutoLot.Api - DataShapingController.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/28
// ==================================

namespace AutoLot.Api.Controllers.Specials;

[ApiVersionNeutral]
public class DataShapingController(IAppLogger appLogger, IDriverRepo driverRepo, IDataShaper<Driver> dataShaper) : BaseAppController(appLogger)
{
    [HttpGet]
    [ProducesResponseType<List<Driver>>(StatusCodes.Status200OK)]
    [EndpointSummary("List drivers with selected fields")]
    [EndpointDescription("Returns driver records containing only the requested fields. Example: GET /api/datashaping?fields=PersonInformation.")]
    public ActionResult<List<Driver>> GetFromQuery([Description("Comma-separated list of driver fields to include in each result."), FromQuery] string fields) => Ok(dataShaper.ShapeData(driverRepo.GetAllAsList(), fields));

    [HttpPost("{id}")]
    [ProducesResponseType<Driver>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [EndpointSummary("Update driver fields")]
    [EndpointDescription("Updates selected driver fields from a JSON object supplied in the values query parameter. Example: POST /api/datashaping/1?values=%7B%22personInformation%22%3A%7B%7D%7D.")]
    public ActionResult<Driver> UpdateDriverFromValues([Description("The identifier of the driver to update.")] int id, [Description("A JSON object containing the driver fields to update, supplied as a query parameter."), FromQuery] string values)
    {
        if (string.IsNullOrWhiteSpace(values))
        {
            return BadRequest("values query parameter is required.");
        }

        Dictionary<string, string> convertedValues;
        try
        {
            convertedValues = JsonSerializer.Deserialize<Dictionary<string, string>>(values);
        }
        catch (JsonException)
        {
            return BadRequest("values must be a valid JSON object.");
        }

        var driver = driverRepo.Find(id);
        if (driver == null)
        {
            return NoContent();
        }

        dataShaper.UpdateData(driver, convertedValues);
        driverRepo.Update(driver);
        return Ok(driver);
    }
}