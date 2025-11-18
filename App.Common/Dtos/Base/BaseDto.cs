using System.Text.Json.Serialization;

namespace App.Common.Dtos.Base
{
    public class BaseDto
    {
        [JsonIgnore]

        public int Id { get; set; }=new int();
        [JsonIgnore]
        public string? CreatedBy { get; set; }
        [JsonIgnore]

        public DateTime? CreatedOn { get; set; }
        [JsonIgnore]

        public string? UpdatedBy { get; set; }
        [JsonIgnore]

        public DateTime? UpdatedOn { get; set; }
    }
}
