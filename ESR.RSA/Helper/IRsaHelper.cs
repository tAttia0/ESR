namespace ESR.RSA.Helper
{
    public interface IRsaHelper
    {
        string Encrypt(string text);
        string Decrypt(string encrypted);
        string GePublicKeyStringFromPemFile();
    }
}
