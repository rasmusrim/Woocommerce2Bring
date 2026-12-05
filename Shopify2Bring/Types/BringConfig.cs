namespace Shopify2Bring.Types;

public class BringConfig
{
    public string ApiKey { get; set; } = "";
    public string ApiUid { get; set; } = "";
    public string ApiClientUrl { get; set; } = "https://betlehemforlag.no";
    public string CustomerNumber { get; set; } = "20014866055";
    public string DefaultProductId { get; set; } = "3584";
    public bool TestMode { get; set; }
}
