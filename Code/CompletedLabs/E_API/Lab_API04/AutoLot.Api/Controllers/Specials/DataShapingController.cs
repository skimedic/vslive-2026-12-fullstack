// Copyright Information
// ==================================
// AutoLot - AutoLot.Api - DataShapingController.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/28
// ==================================

namespace AutoLot.Api.Controllers.Specials;

public class DataShapingController(IAppLogger appLogger, IDriverRepo driverRepo, IDataShaper<Driver> dataShaper) : BaseAppController(appLogger)
{
    [HttpGet]
    [Produces("application/json")]
    public ActionResult<List<Driver>> GetFromQuery([FromQuery] string fields) => Ok(dataShaper.ShapeData(driverRepo.GetAllAsList(), fields));

    [HttpPost("{id}")]
    public ActionResult<Driver> UpdateDriverFromValues(int id, [FromQuery] string values)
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