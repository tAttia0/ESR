using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

using System.Xml;
using SAMP_ASPNet;



public partial class Consume : System.Web.UI.Page 
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // replace with an instance of the users account.
        AccountSettings accountSettings = new AccountSettings();

        SAMP_ASPNet.Saml.Response samlResponse = new SAMP_ASPNet.Saml.Response(accountSettings);
        samlResponse.LoadXmlFromBase64(Request.Form["SAMLResponse"]);

        if (samlResponse.IsValid())
        {
            Response.Write("OK!");
            Response.Write("Name ID -"+samlResponse.GetNameID()+"</br>");
            Response.Write("QLID -" + samlResponse.GetAttribute("QLID") + "</br>");
            Response.Write("GivenName -" + samlResponse.GetAttribute("GivenName") + "</br>");
            Response.Write("SurName -" + samlResponse.GetAttribute("SurName") + "</br>");
            Response.Write("DisplayName -" + samlResponse.GetAttribute("DisplayName") + "</br>");
            Response.Write("EmailAddress -" + samlResponse.GetAttribute("EmailAddress") + "</br>");

        }
        else
        {
            Response.Write("Failed");
        }
    }
}
