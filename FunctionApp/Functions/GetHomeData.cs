using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Repositories.Services.Interfaces;

namespace FunctionApp.Functions;

public class GetHomeData
{
    private readonly ILogger<GetHomeData> _logger;
    private readonly ISoftwareAppDataService _softwareAppDataService;

    public GetHomeData(
        ILogger<GetHomeData> logger,
        ISoftwareAppDataService softwareAppDataService
    )
    {
        _logger = logger;
        _softwareAppDataService = softwareAppDataService;
    }

    [Function("GetHomeData")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequest req)
    {
        int page = 1;
        int perPage = 10;        
        int.TryParse(req.Query["page"], out page);
        int.TryParse(req.Query["per_page"], out perPage);

        var softwareApps = _softwareAppDataService.GetHomeData(page, perPage);
        
        return new OkObjectResult(JsonConvert.SerializeObject(softwareApps));
    }
}