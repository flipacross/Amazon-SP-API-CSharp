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
    /// A claim code.
    /// </summary>
    public class ClaimCode
    {
        /// <summary>
        /// The claim code type; see ClaimCodeTypeValues.
        /// </summary>
        [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
        public string Type { get; set; }

        /// <summary>
        /// The claim code value.
        /// </summary>
        [JsonProperty("value", NullValueHandling = NullValueHandling.Ignore)]
        public string Value { get; set; }
    }

    /// <summary>
    /// Documented values of ClaimCode.Type.
    /// </summary>
    public static class ClaimCodeTypeValues
    {
        public const string Group = "GROUP";
        public const string Individual = "INDIVIDUAL";
    }
}
