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
    /// What the buyer must purchase and redeem.
    /// </summary>
    public class PurchaseRequirements
    {
        /// <summary>
        /// The items the purchase condition counts.
        /// </summary>
        [JsonProperty("selection", NullValueHandling = NullValueHandling.Ignore)]
        public Selection Selection { get; set; }

        /// <summary>
        /// The purchase condition.
        /// </summary>
        [JsonProperty("condition", NullValueHandling = NullValueHandling.Ignore)]
        public PurchaseCondition Condition { get; set; }

        /// <summary>
        /// The claim code, when one is required.
        /// </summary>
        [JsonProperty("claimCode", NullValueHandling = NullValueHandling.Ignore)]
        public ClaimCode ClaimCode { get; set; }
    }
}
