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
    /// An item-level benefit.
    /// </summary>
    public class ItemBenefit
    {
        /// <summary>
        /// The item benefit type; see ItemBenefitTypeValues.
        /// </summary>
        [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
        public string Type { get; set; }

        /// <summary>
        /// The fixed or discounted price.
        /// </summary>
        [JsonProperty("price", NullValueHandling = NullValueHandling.Ignore)]
        public Currency Price { get; set; }

        /// <summary>
        /// The item discount.
        /// </summary>
        [JsonProperty("discount", NullValueHandling = NullValueHandling.Ignore)]
        public Discount Discount { get; set; }

        /// <summary>
        /// How many times a customer can use the benefit.
        /// </summary>
        [JsonProperty("perCustomerUses", NullValueHandling = NullValueHandling.Ignore)]
        public int? PerCustomerUses { get; set; }
    }

    /// <summary>
    /// Documented values of ItemBenefit.Type.
    /// </summary>
    public static class ItemBenefitTypeValues
    {
        public const string FixedPrice = "FIXED_PRICE";
        public const string DiscountedPrice = "DISCOUNTED_PRICE";
    }
}
