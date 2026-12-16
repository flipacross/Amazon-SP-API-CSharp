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
    /// A promotion, as searchPromotions summarises it and as getPromotion returns it (getPromotion's response is this object, unwrapped).
    /// </summary>
    public class Promotion : PromotionRevisionAttributes
    {
        /// <summary>
        /// The lifecycle status; see PromotionStatusValues.
        /// </summary>
        [JsonProperty("status", NullValueHandling = NullValueHandling.Ignore)]
        public string Status { get; set; }

        /// <summary>
        /// Present only when an edit is processing or was rejected.
        /// </summary>
        [JsonProperty("latestRevision", NullValueHandling = NullValueHandling.Ignore)]
        public LatestRevision LatestRevision { get; set; }
    }

    /// <summary>
    /// Documented values of Promotion.Status.
    /// </summary>
    public static class PromotionStatusValues
    {
        public const string Processing = "PROCESSING";
        public const string Upcoming = "UPCOMING";
        public const string Running = "RUNNING";
        public const string Expired = "EXPIRED";
        public const string Failed = "FAILED";
        public const string Cancelling = "CANCELLING";
        public const string Cancelled = "CANCELLED";
    }
}
