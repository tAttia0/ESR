using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SAMP_ASPNet

{
    public class AccountSettings
    {
        //Certificate in PEM format to be changes as provided by SSO Team
        public string certificate = "-----BEGIN CERTIFICATE-----MIIC8DCCAdigAwIBAgIQRj738DWrlrtNdm5u9qmivzANBgkqhkiG9w0BAQsFADA0MTIwMAYDVQQDEylNaWNyb3NvZnQgQXp1cmUgRmVkZXJhdGVkIFNTTyBDZXJ0aWZpY2F0ZTAeFw0xNzExMTYxMDQ5MDZaFw0yMDExMTYxMDQ5MDdaMDQxMjAwBgNVBAMTKU1pY3Jvc29mdCBBenVyZSBGZWRlcmF0ZWQgU1NPIENlcnRpZmljYXRlMIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAoDV1Sk8AGcfkGgiujJHcRvqR22uRNAv7OPPSjkBdqz/m+P9NcZgIFRKZ9OuwOTJW/wjwSR+9cWmihpxZnBncCvffDF6mIe6AV4C3jOO2lhfRqfQ7dR60xwaNBsYkD6Coky4szVMfPL82we06Xej80IYCtXIQNs35sZZGLFMMwvEtH1CMKAhCLXcqdRiE2b7z3jNHI+e88NPmNfFuyShNB9b8AtKVeRFmd+8I0xZ4prezDbK8L4gRUxlojBXjCpvyqDiZ42f8FEpr41N0qE/rhcNHTMLDihLA0NF4ckCE1JP5YyBTLQiHwDRbsFpzLdFTs8Gzub2ZTGtSHXMBKnp3VwIDAQABMA0GCSqGSIb3DQEBCwUAA4IBAQAVridL+ac/2UZdKQTocMUcKhaV4t9s/Ce0jhk0u/06ZDTEuZ2JWqASWob3J83QTqhT9VkrAz3PFNrTpLf7k1hdxf+d7KBOK9L4Hu1lszFeOpCglXK8ivZfgukuYva9/eRZGqhskDOtKzsJ0pSmjL44cqoEXvyiMkMb7J2LcWergK7YenLY/QKROePylEVDPVaGN3Gt1Ddigi3gbsPatXOuSD+dIdeGoCAwhZ9Qp8BUI+BudX0ij9jmltR8zwi52n9Mot7DXFV16moJkgCDdZVuCwhnz8KwZvUazA+JAEZpYik3ZzYL3Nc36E6n4VT1lcEHJwc63cUXVht46DE3MwVA-----END CERTIFICATE-----";
             
        // IDP URL same for all
        public string idp_sso_target_url = "https://login.microsoftonline.com/ae4df1f7-611e-444f-897e-f964e1205171/saml2";

    }
}