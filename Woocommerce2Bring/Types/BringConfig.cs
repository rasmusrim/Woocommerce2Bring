namespace Woocommerce2Bring.Types;

public class BringConfig
{
    public string ApiKey { get; set; } = "";
    public string ApiUid { get; set; } = "";
    public string ApiClientUrl { get; set; } = "";
    public string CustomerNumber { get; set; } = "";
    public string DefaultProductId { get; set; } = "";
    public bool TestMode { get; set; }
}
