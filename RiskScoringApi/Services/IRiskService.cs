// IRiskService.cs acts as the job description for the risk engine
// no maths or db cod
// instead it simply declares the 3 operations any risk service must be able to perform
// in order to separate what the API does from how it does


// import DTOs folder so this file recognizes types like EvaluateTransactionRequest...
using RiskScoringApi.DTOs; 

// groups this file under RiskScorApi.Services namespace so other layers like Controllers/ can import it cleanly
namespace RiskScoringApi.Services;

// interface: a blueprinnt containing only method signatures, zero implementation logic
// use interface since it decouples TransactionsController from the RiskService class. 

public interface IRiskService
{
    // async lets the API handle thousands of users at the same time without freezing while waiting fro slow tasks like database queries and IRiskService.cs acts as the official menu
    
    // evaluate a new transaction
    Task<EvaluateTransactionResponse> EvaluateAsync(EvaluateTransactionRequest request);
    // look up a past transaction by ID
    Task<EvaluateTransactionResponse?> GetByIdAsync(Guid id);
    // summarize an accounts overall risk
    Task<AccountRiskSummaryResponse?> GetAccountRiskSummaryResponseAsync (string accountId);

}