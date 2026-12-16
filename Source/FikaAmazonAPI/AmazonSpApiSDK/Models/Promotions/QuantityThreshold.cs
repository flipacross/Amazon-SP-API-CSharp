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
    /// A quantity the buyer must reach.
    /// </summary>
    public class QuantityThreshold
    {
        /// <summary>
        /// The threshold type; see QuantityThresholdTypeValues.
        /// </summary>
        [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
        public string Type { get; set; }

        /// <summary>
        /// The quantity.
        /// </summary>
        [JsonProperty("quantity", NullValueHandling = NullValueHandling.Ignore)]
        public int? Quantity { get; set; }
    }

    /// <summary>
    /// Documented values of QuantityThreshold.Type.
    /// </summary>
    public static class QuantityThresholdTypeValues
    {
        public const string AtLeast = "AT_LEAST";
        public const string ForEach = "FOR_EACH";
    }
}
