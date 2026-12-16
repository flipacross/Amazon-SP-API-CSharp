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
    /// An item in a promotion selection.
    /// </summary>
    public class Item
    {
        /// <summary>
        /// The ASIN.
        /// </summary>
        [JsonProperty("asin", NullValueHandling = NullValueHandling.Ignore)]
        public string Asin { get; set; }

        /// <summary>
        /// The SKU.
        /// </summary>
        [JsonProperty("sku", NullValueHandling = NullValueHandling.Ignore)]
        public string Sku { get; set; }

        /// <summary>
        /// The item-level benefit (deals and price discounts).
        /// </summary>
        [JsonProperty("benefit", NullValueHandling = NullValueHandling.Ignore)]
        public ItemBenefit Benefit { get; set; }

        /// <summary>
        /// The item-level budget.
        /// </summary>
        [JsonProperty("budget", NullValueHandling = NullValueHandling.Ignore)]
        public Budget Budget { get; set; }
    }
}
