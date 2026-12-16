// Copyright Information
// ==================================
// AutoLot - AutoLot.Api - ScalarExamplesController.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/28
// ==================================

namespace AutoLot.Api.Controllers.Specials;

[ApiVersionNeutral]
public class ScalarExamplesController(IAppLogger appLogger) : BaseAppController(appLogger)
{
    [HttpGet("internal-status1")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [EndpointSummary("Get internal service status")]
    [EndpointDescription("Returns the service's running status for internal use. Example: GET /api/scalarexamples/internal-status1.")]
    [ExcludeFromApiReference]
    public IActionResult ExcludedFromScalarUIEndpoint()
    {
        return Ok("Running");
    }

    [HttpGet("internal-status2")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [EndpointSummary("Get internal service status without API documentation")]
    [EndpointDescription("Returns the service's running status; this action is omitted from endpoint descriptions. Example: GET /api/scalarexamples/internal-status2.")]
    [ExcludeFromDescription]
    public IActionResult ExcludedFromDocumentEndpoint()
    {
        return Ok("Running");
    }

    [HttpGet("documents-stable")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [EndpointSummary("Get stable document status")]
    [EndpointDescription("Returns an empty success response for the stable-document example. Example: GET /api/scalarexamples/documents-stable.")]
    [Stability(Stability.Stable)]
    [CodeSample("curl -X GET https://api.example.com/documents", ScalarTarget.Shell)]
    public IActionResult StableDocuments()
    {
        return Ok();
    }

    [HttpGet("documents-experimental")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [EndpointSummary("Get experimental document status")]
    [EndpointDescription("Returns an empty success response for the experimental-document example. Example: GET /api/scalarexamples/documents-experimental.")]
    [Stability(Stability.Experimental)]
    public IActionResult ExperimentalDocuments()
    {
        return Ok();
    }

    [HttpGet("documents-deprecated")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [EndpointSummary("Get deprecated document status")]
    [EndpointDescription("Returns an empty success response for the deprecated-document example. Example: GET /api/scalarexamples/documents-deprecated.")]
    [Stability(Stability.Deprecated)]
    public IActionResult DeprecatedDocuments()
    {
        return Ok();
    }

    [HttpGet("documents-badge")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [EndpointSummary("Get document badge example")]
    [EndpointDescription("Returns an empty success response for the document badge example. Example: GET /api/scalarexamples/documents-badge.")]
    [Badge("New")]
    [Badge("V2", BadgePosition.After, "#007bff")]
    public IActionResult BadgeDocuments()
    {
        return Ok();
    }
}