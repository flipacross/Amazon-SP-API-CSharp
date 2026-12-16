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
    /// A fee charged up front.
    /// </summary>
    public class UpfrontFee
    {
        /// <summary>
        /// The fee rate.
        /// </summary>
        [JsonProperty("rate", NullValueHandling = NullValueHandling.Ignore)]
        public Currency Rate { get; set; }

        /// <summary>
        /// How often the fee is charged; see FeeFrequencyValues.
        /// </summary>
        [JsonProperty("frequency", NullValueHandling = NullValueHandling.Ignore)]
        public string Frequency { get; set; }
    }

    /// <summary>
    /// Documented values of UpfrontFee.Frequency.
    /// </summary>
    public static class FeeFrequencyValues
    {
        public const string OneTime = "ONE_TIME";
        public const string Daily = "DAILY";
    }
}
