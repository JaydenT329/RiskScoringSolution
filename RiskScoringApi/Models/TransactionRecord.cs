namespace RiskScoringApi.Models;

// database table schema

// contains all fields, including server generated ones


public class TransactionRecord // use class rather than record bc class is mutable, so it can track changes, populate field from datables
{
    public Guid Id {get; set;} = Guid.NewGuid();
    public string AccountId {get; set;} = string.Empty;
    public decimal Amount {get; set;} 
    public string Currency {get; set;} = "HKD";
    public string CountryCode {get; set;} = string.Empty;
    public int RiskScore {get; set;}
    public string Decision {get; set;} = string.Empty;
    public DateTime EvaluatedAtUtc {get; set;} = DateTime.UtcNow;
}