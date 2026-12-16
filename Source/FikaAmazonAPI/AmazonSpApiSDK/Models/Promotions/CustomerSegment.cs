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
    /// A customer segment a promotion targets.
    /// </summary>
    public class CustomerSegment
    {
        /// <summary>
        /// The segment type; see CustomerSegmentTypeValues.
        /// </summary>
        [JsonProperty("segmentType", NullValueHandling = NullValueHandling.Ignore)]
        public string SegmentType { get; set; }

        /// <summary>
        /// The segment id.
        /// </summary>
        [JsonProperty("segmentId", NullValueHandling = NullValueHandling.Ignore)]
        public string SegmentId { get; set; }

        /// <summary>
        /// Details of the segment.
        /// </summary>
        [JsonProperty("segmentDetails", NullValueHandling = NullValueHandling.Ignore)]
        public CustomerSegmentDetails SegmentDetails { get; set; }
    }

    /// <summary>
    /// Documented values of CustomerSegment.SegmentType.
    /// </summary>
    public static class CustomerSegmentTypeValues
    {
        public const string Brand = "BRAND";
        public const string Program = "PROGRAM";
    }
}
