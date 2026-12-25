// RiskService.cs the business logic engine that calc risk scores and queries the db per request
// whereas Program.cs is the startup config file that wires up services, middleware, and the web server once when the app lauches


using System.Transactions;
using Microsoft.EntityFrameworkCore; // use async EF Core methods like CountAsync(), ...
using RiskScoringApi.Data;
using RiskScoringApi.DTOs;
using RiskScoringApi.Models;

namespace RiskScoringApi.Services;


public class RiskService : IRiskService // declares riskservice and promises it implements every method in IRiskService
{
    private readonly RiskDbContext _db; // readonly: can only be set in constructor
    private readonly ILogger<RiskService> _logger;
    private static readonly HashSet <string> HighRiskCountries = new(StringComparer.OrdinalIgnoreCase) {"XX", "YY"}; // static readonly = created once in memory for the whole app

    // constructor, has to have the exact same name as the class RiskService
    // dependency injection
    public RiskService(RiskDbContext db, ILogger<RiskService> logger) //asp.net automatically injects these two objects
    {
        _db = db;
        _logger = logger;
    }



    // method 1: EvaluateAsync (scoring rules and saving)
    public async Task<EvaluateTransactionResponse> EvaluateAsync(EvaluateTransactionRequest request)
    {
        int score = 10;
        var currency = request.Currency.ToUpperInvariant();

        if ((currency=="USD" && request.Amount >10_000m) || (currency!="USD" && request.Amount > 50_000m))
        {
            score += 40;
        }

        if (HighRiskCountries.Contains(request.CountryCode))
        {
            score += 50;
        }

        var oneHourAgo = DateTime.UtcNow.AddHours(-1);
        var recentCount = await _db.Transactions.CountAsync(t => t.AccountId == request.AccountId && t.EvaluatedAtUtc >= oneHourAgo);

        if (recentCount >= 3)
        {
            score += 25;
        }

        score = Math.Min(score, 100);

        string decision = score switch
        {
            >= 70 => "Rejected",
            >= 40 => "ManualReview",
            _ => "Approved"  // '_' the default catch-all
        };

        var record = new TransactionRecord
        {
            AccountId = request.AccountId,
            Amount = request.Amount,
            Currency = currency,
            CountryCode = request.CountryCode.ToUpperInvariant(),
            RiskScore = score,
            Decision = decision,
            EvaluatedAtUtc = DateTime.UtcNow

        };

        _db.Transactions.Add(record);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Evaluated Tx {TxId} for Account {AccountId}: Score = {Score}, Decision = {Decision}", record.Id, record.AccountId, record.RiskScore, record.Decision);

        return MapToResponse(record);

    }




    // method 2: GetById
    public async Task<EvaluateTransactionResponse?> GetByIdAsync(Guid id)
    {
        var record = await _db.Transactions.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
        return record is null ? null:MapToResponse(record);
    }


    // method 3: GetAccountSummaryAsync
    public async Task<AccountRiskSummaryResponse?> GetAccountRiskSummaryResponseAsync(string accountId)
    {
        var accountTxs = await _db.Transactions
            .AsNoTracking()
            .Where(t => t.AccountId == accountId)
            .ToListAsync();
        
        if (accountTxs.Count == 0) return null;

        return new AccountRiskSummaryResponse(
            AccountId: accountId,
            TotalTransactions: accountTxs.Count,
            TotalAmount: accountTxs.Sum(t => t.Amount),
            AverageRiskScore: Math.Round(accountTxs.Average(t => t.RiskScore), 2),
            FlaggedCount: accountTxs.Count(t => t.Decision is "ManualReview" or "Rejected")
        );
    }





    // private helper
    private static EvaluateTransactionResponse MapToResponse(TransactionRecord r) =>
        new(r.Id, r.AccountId, r.Amount, r.Currency, r.RiskScore, r.Decision, r.EvaluatedAtUtc);


    
}