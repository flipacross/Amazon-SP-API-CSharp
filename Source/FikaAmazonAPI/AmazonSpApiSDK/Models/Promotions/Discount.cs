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
    /// A discount.
    /// </summary>
    public class Discount
    {
        /// <summary>
        /// The discount type; see DiscountTypeValues.
        /// </summary>
        [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
        public string Type { get; set; }

        /// <summary>
        /// The percentage off.
        /// </summary>
        [JsonProperty("percentOff", NullValueHandling = NullValueHandling.Ignore)]
        public decimal? PercentOff { get; set; }

        /// <summary>
        /// The amount off.
        /// </summary>
        [JsonProperty("amountOff", NullValueHandling = NullValueHandling.Ignore)]
        public decimal? AmountOff { get; set; }

        /// <summary>
        /// The ISO 4217 currency code of AmountOff.
        /// </summary>
        [JsonProperty("currencyCode", NullValueHandling = NullValueHandling.Ignore)]
        public string CurrencyCode { get; set; }
    }

    /// <summary>
    /// Documented values of Discount.Type.
    /// </summary>
    public static class DiscountTypeValues
    {
        public const string PercentageOff = "PERCENTAGE_OFF";
        public const string AmountOff = "AMOUNT_OFF";
        public const string FreeItem = "FREE_ITEM";
    }
}
