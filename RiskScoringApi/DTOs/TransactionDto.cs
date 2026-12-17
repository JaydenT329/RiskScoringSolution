using System.ComponentModel.DataAnnotations; //give built-in validation tags like [Required] [Range] [StringLength]


namespace RiskScoringApi.DTOs;

// api input/output contract (what the user sees)
// only contains fields that client provides


public record EvaluateTransactionRequest( // use record at DTOs bc they are immutable, so once a request arrives, its values shouldnt be modified while traveling from the Controller to the Service
    [Required] string AccountId,
    [Range(0.01, 100_000_000, ErrorMessage = "Amount must be greater than 0.")] decimal Amount,
    [Required, StringLength(3, MinimumLength = 3)] string Currency,
    [Required, StringLength(2, MinimumLength = 2)] string CountryCode
);




public record EvaluateTransactionResponse(
    Guid TransactionId,
    string AccountId,
    decimal Amount,
    string Currency,
    int RiskScore,
    string Decision,
    DateTime EvaluatedAtUtc
);

public record AccountRiskSummaryResponse(
    string AccountId,
    int TotalTransactions,
    decimal TotalAmount,
    double AverageRiskScore,
    int FlaggedCount
);



