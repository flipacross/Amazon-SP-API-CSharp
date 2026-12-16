/*
 * The Selling Partner API for Promotions
 *
 * OpenAPI spec version: 2025-12-01
 * Generated from: https://github.com/amzn/selling-partner-api-models/blob/main/models/promotions-api-model/promotions_2025-12-01.json
 *
 * Every enum-valued property is a string, so a value Amazon adds later never throws on deserialisation.
 * The documented values live in the static *Values class beside the model.
 */

using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace FikaAmazonAPI.AmazonSpApiSDK.Models.Promotions
{
    /// <summary>
    /// When a promotion runs.
    /// </summary>
    public class Schedule
    {
        /// <summary>
        /// The start of the promotion.
        /// </summary>
        [JsonConverter(typeof(PromotionUtcDateTimeConverter))]
        [JsonProperty("startDate", NullValueHandling = NullValueHandling.Ignore)]
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// The end of the promotion.
        /// </summary>
        [JsonConverter(typeof(PromotionUtcDateTimeConverter))]
        [JsonProperty("endDate", NullValueHandling = NullValueHandling.Ignore)]
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// The event the promotion belongs to.
        /// </summary>
        [JsonProperty("eventId", NullValueHandling = NullValueHandling.Ignore)]
        public string EventId { get; set; }
    }
}
