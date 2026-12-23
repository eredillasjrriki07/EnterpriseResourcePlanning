using MasterData.Api.Web;
using MasterData.Application.Exports;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MasterData.Api.Controllers;

[ApiController]
[Route("api/v1/master-data/[controller]")]
[Produces("application/json")]
public abstract class BaseApiController : ControllerBase
{
    // 201 for something that has no URL of its own to read it from, such as an address
    protected IActionResult CreatedPart(object response) =>
        StatusCode(StatusCodes.Status201Created, response);

    protected IActionResult Download(ExportFile file) =>
        File(file.Content, file.ContentType, file.FileName);

    protected IActionResult NotFoundProblem(string code, string title) =>
        new ObjectResult(ProblemResponses.Create(HttpContext, StatusCodes.Status404NotFound, code, title))
        {
            StatusCode = StatusCodes.Status404NotFound,
            ContentTypes = { "application/problem+json" }
        };
}
