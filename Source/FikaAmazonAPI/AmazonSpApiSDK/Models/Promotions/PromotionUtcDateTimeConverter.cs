using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace FikaAmazonAPI.AmazonSpApiSDK.Models.Promotions
{
    /// <summary>
    /// Reads Amazon's ISO 8601 timestamps ("Z" or "+00:00") as UTC instead of the machine's local time.
    /// </summary>
    public class PromotionUtcDateTimeConverter : IsoDateTimeConverter
    {
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            var value = base.ReadJson(reader, objectType, existingValue, serializer);
            return value is DateTime dateTime ? dateTime.ToUniversalTime() : value;
        }
    }
}
