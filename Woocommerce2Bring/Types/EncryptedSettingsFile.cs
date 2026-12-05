namespace Woocommerce2Bring.Types;

public class EncryptedSettingsFile
{
    public byte[] Salt { get; set; } = [];
    public byte[] Nonce { get; set; } = [];
    public byte[] Tag { get; set; } = [];
    public byte[] Ciphertext { get; set; } = [];
}
