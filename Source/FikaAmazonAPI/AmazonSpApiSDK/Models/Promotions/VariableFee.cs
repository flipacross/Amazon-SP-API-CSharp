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
    /// A fee charged on sales.
    /// </summary>
    public class VariableFee
    {
        /// <summary>
        /// The percentage of sales.
        /// </summary>
        [JsonProperty("salesPercentage", NullValueHandling = NullValueHandling.Ignore)]
        public decimal? SalesPercentage { get; set; }

        /// <summary>
        /// The cap of the fee.
        /// </summary>
        [JsonProperty("feeCapAmount", NullValueHandling = NullValueHandling.Ignore)]
        public Currency FeeCapAmount { get; set; }
    }
}
