using Newtonsoft.Json;

namespace EmailTool.Models
{
    public class MailMsgConfig
    {
        [JsonProperty("companyname")]
        public string CompanyName { get; set; }

        [JsonProperty("mesagetype")]
        public string MessageType { get; set; }

        [JsonProperty("sendername")]
        public string SenderName { get; set; } // This will hold 'smtp.sendgrid.net'

        [JsonProperty("messagefrom")]
        public string MessageFrom { get; set; } // This will hold 'eDisconnection@edl.lk' or 'ebill@edl.lk'

        [JsonProperty("senderport")]
        public int SenderPort { get; set; }

        [JsonProperty("senderusername")]
        public string SenderUserName { get; set; }

        [JsonProperty("senderpasswd")]
        public string SenderPasswd { get; set; }

        [JsonProperty("active")]
        public string Active { get; set; }
    }
}