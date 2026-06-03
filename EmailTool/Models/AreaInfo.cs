using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmailTool.Models
{
    public class AreaInfo
    {
        [JsonProperty("area_code")]
        public string AreaCode { get; set; }

        [JsonProperty("area_name")]
        public string AreaName { get; set; }

        [JsonProperty("ar_email")]
        public string ArEmail { get; set; }

        [JsonProperty("ar_email_2")]
        public string ArEmail2 { get; set; }

        [JsonProperty("ar_tel_1")]
        public string Telephone { get; set; }

        [JsonIgnore]
        public string DisplayText => $"{AreaCode} - {AreaName}";
    }
}
