

using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Net;
using System.Xml;
using System.IO;

using System.Reflection;

namespace PaymentExpress
{
    namespace PxPay
    {
        public class PxPay
        {
            private string _WebServiceUrl; 
            private string _PxPayUserId;
            private string _PxPayKey;

            public PxPay(string PxPayUserId, string PxPayKey, string WebServiceUrl)
            {
                _PxPayUserId = PxPayUserId;
                _PxPayKey = PxPayKey;
                _WebServiceUrl = WebServiceUrl;
            }


            public ResponseOutput ProcessResponse(string xml)
            {
                return new ResponseOutput(SubmitXml(xml));
            }

           
            public RequestOutput GenerateRequest(string xml)
            {
               return new RequestOutput(SubmitXml(xml)); 
            }

            private string SubmitXml(string InputXml)
            {
                HttpWebRequest webReq = (HttpWebRequest)WebRequest.Create(_WebServiceUrl);
                webReq.Method = "POST";

                byte[] reqBytes;

                reqBytes = System.Text.Encoding.UTF8.GetBytes(InputXml);
                webReq.ContentType = "application/x-www-form-urlencoded";
                webReq.ContentLength = reqBytes.Length;
                webReq.Timeout = 5000;
                Stream requestStream = webReq.GetRequestStream();
                requestStream.Write(reqBytes, 0, reqBytes.Length);
                requestStream.Close();

                HttpWebResponse webResponse = (HttpWebResponse)webReq.GetResponse();
                using (StreamReader sr = new StreamReader(webResponse.GetResponseStream(), System.Text.Encoding.ASCII))
                {
                    return sr.ReadToEnd();
                }
            }

         
            public string GenerateRequestXml(RequestInput input)
            {

                StringWriter sw = new StringWriter();
               

                XmlWriterSettings settings = new XmlWriterSettings();
                settings.Indent = true;
                settings.NewLineOnAttributes = false;
                settings.OmitXmlDeclaration = true;

                using (XmlWriter writer = XmlWriter.Create(sw, settings))
                {
                    
                    writer.WriteStartDocument();
                    writer.WriteStartElement("GenerateRequest");
                    writer.WriteElementString("PxPayUserId", _PxPayUserId);
                    writer.WriteElementString("PxPayKey", _PxPayKey);

                    PropertyInfo[] properties = input.GetType().GetProperties();

                    foreach (PropertyInfo prop in properties)
                    {
                        if (prop.CanWrite) {
                            string val = (string)prop.GetValue(input, null);

                            if (val != null || val != string.Empty) {

                                writer.WriteElementString(prop.Name, val);
                            }

                        }
                    }
                   //  writer.WriteEndElement();
                    writer.WriteFullEndElement();
                    writer.WriteEndDocument();
                    writer.Flush();
                }

                return sw.ToString();
            }

         
            public string ProcessResponseXml(string result)
            {

                StringWriter sw = new StringWriter();

                XmlWriterSettings settings = new XmlWriterSettings();
                settings.Indent = true;
                settings.NewLineOnAttributes = false;
                settings.OmitXmlDeclaration = true;

                using (XmlWriter writer = XmlWriter.Create(sw, settings))
                {
                    writer.WriteStartDocument();
                    writer.WriteStartElement("ProcessResponse");
                    writer.WriteElementString("PxPayUserId", _PxPayUserId);
                    writer.WriteElementString("PxPayKey", _PxPayKey);
                    writer.WriteElementString("Response", result);
                    writer.WriteEndElement();
                    writer.WriteEndDocument();
                    writer.Flush();
                }

                return sw.ToString();
            }

        }
        

        public class RequestInput
        {
            public string AmountInput {get; set;} = "";
            public string BillingId {get; set;} = "";
            public string CurrencyInput {get; set;} = "";
            public string DpsBillingId {get; set;} = "";
            public string DpsTxnRef {get; set;} = "";
            public string EmailAddress {get; set;} = "";
            public string EnableAddBillCard {get; set;} = "";
            public string MerchantReference {get; set;} = "";
            public string TxnData1 {get; set;} = "";
            public string TxnData2 {get; set;} = "";
            public string TxnData3 {get; set;} = "";
            public string TxnType {get; set;} = "";
            public string TxnId {get; set;} = "";
            public string UrlFail {get; set;} = "";
            public string UrlSuccess {get; set;} = "";
            public string Opt {get; set;} = "";
          

        }

        public class RequestOutput
        {

            public RequestOutput(string Xml)
            {
                this.xml = Xml;
                SetProperty();
            }

            public string xml { get; set; }
            public string valid { get; set; }
            public string URI { get; set; }
            public string Url
            {
                get
                {
                    string ret = null;
                    try {
                        ret = URI.Replace("&amp;", "&");
                    } catch (Exception ex) {

                    }

                    return ret;
                }
            }
            public string Reco { get; set; }
            public string ResponseText { get; set; }


            private void SetProperty()
            {

                XmlReader reader = XmlReader.Create(new StringReader(xml));

                while (reader.Read())
                {
                    PropertyInfo prop;
                    if (reader.NodeType == XmlNodeType.Element)
                    {
                        prop = this.GetType().GetProperty(reader.Name);
                        if (prop != null)
                        {
                            this.GetType().GetProperty(reader.Name).SetValue(this, reader.ReadString(), System.Reflection.BindingFlags.Default, null, null, null);
                        }
                        if (reader.HasAttributes)
                        {

                            for (int count = 0; count < reader.AttributeCount; count++)
                            {
                                //Read the current attribute
                                reader.MoveToAttribute(count);
                                prop = this.GetType().GetProperty(reader.Name);
                                if (prop != null)
                                {
                                    this.GetType().GetProperty(reader.Name).SetValue(this, reader.Value, System.Reflection.BindingFlags.Default, null, null, null);
                                }
                            }
                        }
                    }
                }

            }
        }

        public class ResponseOutput
        {

            public ResponseOutput(string Xml)
            {
                xml = Xml;
                SetProperty();
            }

            public string valid {get; set;} = null;
            public string AmountSettlement {get; set;} = null;
            public string AuthCode {get; set;} = null;
            public string CardName {get; set;} = null;
            public string CardNumber {get; set;} = null;
            public string DateExpiry {get; set;} = null;
            public string DpsTxnRef {get; set;} = null;
            public string Success {get; set;} = null;
            public string ResponseText {get; set;} = null;
            public string DpsBillingId {get; set;} = null;
            public string CardHolderName {get; set;} = null;
            public string CurrencySettlement {get; set;} = null;
            public string TxnData1 {get; set;} = null;
            public string TxnData2 {get; set;} = null;
            public string TxnData3 {get; set;} = null;
            public string TxnType {get; set;} = null;
            public string CurrencyInput {get; set;} = null;
            public string MerchantReference {get; set;} = null;
            public string ClientInfo {get; set;} = null;
            public string TxnId {get; set;} = null;
            public string EmailAddress {get; set;} = null;
            public string BillingId {get; set;} = null;
            public string TxnMac {get; set;} = null;
            public string xml { get; set; } = null;


            // If there are any additional elements or attributes added to the output XML simply add a property of the same name.

            private void SetProperty()
            {

                XmlReader reader = XmlReader.Create(new StringReader(xml));

                while (reader.Read())
                {
                    PropertyInfo prop;
                    if (reader.NodeType == XmlNodeType.Element)
                    {
                        prop = this.GetType().GetProperty(reader.Name);
                        if (prop != null)
                        {
                            this.GetType().GetProperty(reader.Name).SetValue(this, reader.ReadString(), System.Reflection.BindingFlags.Default, null, null, null);
                        }
                        if (reader.HasAttributes)
                        {

                            for (int count = 0; count < reader.AttributeCount; count++)
                            {
                                //Read the current attribute
                                reader.MoveToAttribute(count);
                                prop = this.GetType().GetProperty(reader.Name);
                                if (prop != null)
                                {
                                    this.GetType().GetProperty(reader.Name).SetValue(this, reader.Value, System.Reflection.BindingFlags.Default, null, null, null);
                                }
                            }
                        }
                    }
                }

            }


        }


    }
}
