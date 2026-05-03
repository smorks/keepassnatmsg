using System;
using System.IO;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace KeePassNatMsg.Protocol.Action
{
    public class Request : JsonBase
    {
        private JsonBase _msg;

        public Request(JObject obj) : base(obj)
        {
        }

        public static Request ReadFromStream(Stream s)
        {
            using (var reader = new JsonTextReader(new StreamReader(s)))
            {
                return new Request((JObject)ReadFrom(reader));
            }
        }

        public static Request FromString(string s)
        {
            using (var rdr = new JsonTextReader(new StringReader(s)))
            {
                return new Request((JObject)ReadFrom(rdr));
            }
        }

        public string ClientId
        {
            get
            {
                return GetString("clientID");
            }
        }

        public string Action
        {
            get
            {
                return GetString("action");
            }
        }

        public string Nonce
        {
            get
            {
                return GetString("nonce");
            }
        }

        public byte[] NonceBytes
        {
            get
            {
                return GetBytes("nonce");
            }
        }

        public bool TriggerUnlock
        {
            get
            {
                bool x;
                return bool.TryParse(GetString("triggerUnlock"), out x) && x;
            }
        }

        public JsonBase Message
        {
            get
            {
                return _msg;
            }
        }

        public Response GetResponse()
        {
            return new Response(this);
        }

        public Response GetResponse(bool createMessage)
        {
            return new Response(this, createMessage);
        }

        public bool TryDecrypt()
        {
            try
            {
                _msg = KeePassNatMsgExt.CryptoHelper.DecryptMessage(ClientId, GetBytes("message"), GetBytes("nonce"));
                return true;
            }
            catch (Exception)
            {
                _msg = null;
            }
            return false;
        }
    }
}
