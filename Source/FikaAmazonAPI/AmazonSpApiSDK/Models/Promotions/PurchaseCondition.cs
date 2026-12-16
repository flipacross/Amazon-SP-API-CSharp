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
    /// What the buyer must purchase.
    /// </summary>
    public class PurchaseCondition
    {
        /// <summary>
        /// A quantity threshold.
        /// </summary>
        [JsonProperty("quantityThreshold", NullValueHandling = NullValueHandling.Ignore)]
        public QuantityThreshold QuantityThreshold { get; set; }

        /// <summary>
        /// An amount threshold.
        /// </summary>
        [JsonProperty("amountThreshold", NullValueHandling = NullValueHandling.Ignore)]
        public AmountThreshold AmountThreshold { get; set; }
    }
}
