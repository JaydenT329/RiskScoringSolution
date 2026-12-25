// ~ traffic cops
// catches incoming URL/HTTP requests, checks basic input rules,
// hands work to Services, and sends back HTTP status codes like 200, 404


// e.g. how to hand off work in one request
// say a client sends POST request with JSON
// controller catches the HTTP request at that URL
// DTO unpacks the incoming JSON and do some basic checks
// Services runs the backend engine
// Models holds the complete row, both the users input and the servers results
// DTO packages only the fields the user should see into a clean JSON receipt
// Controller sends it back with 201 Created



using Microsoft.AspNetCore.Mvc; //give access to ControllerBase, [ApiController], [HttpPost], Ok(),...
using RiskScoringApi.DTOs;
using RiskScoringApi.Services;

namespace RiskScoringApi.Controllers;

[ApiController] // asp.net attributes that turn a C# class into an HTTP web endpoint, enables automatic JSON validation like 400 bad request on invalid DTOs
[Route("api/[controller]")] // sets base URL 
public class TransactionController : ControllerBase // inherits bult in HTTP helper methods
{
    private readonly IRiskService _riskService; //variables starting with underscore are private class fields, private class field holding injected service
    public TransactionController(IRiskService riskService) // constructor, asp.net automatically injects a RiskService instance when a request hits this controller
    {
        _riskService = riskService; 
    }

    [HttpPost("evaluate")] // Listens for HTTP Post at /api/transactions/evaluate
    public async Task<ActionResult<EvaluateTransactionResponse>> Evaluate([FromBody] EvaluateTransactionRequest request)
    {
        var result = await _riskService .EvaluateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = result.TransactionId }, result);

    }


    [HttpGet("{id:guid}")] // listen for HTTP GET at /api/transactions/<guid>
    public async Task<ActionResult<EvaluateTransactionResponse>> GetById(Guid id)
    {
        var result = await _riskService.GetByIdAsync(id);
        return result is null ? NotFound(new {Message = $"Transaction {id} not found"}): Ok(result);
        
    }

    [HttpGet("account/{accountId}/summary")] // listen for HTTP GET at /api/transactions/account/<accountId>/summary
    public async Task<ActionResult<AccountRiskSummaryResponse>> GetAccountSummary(string accountId) // asyn fx that tells asp.net that this endpoint can either return an JSON objet or HTTP error helpe or a 200 ok
    {
        var summary = await _riskService.GetAccountRiskSummaryResponseAsync(accountId);
        return summary is null ? NotFound(new {Message = $"No transactions found for account {accountId}."}) : Ok(summary);
    }
}