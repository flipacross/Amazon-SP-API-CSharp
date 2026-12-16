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
    /// The promotion-level benefit.
    /// </summary>
    public class PromotionBenefit
    {
        /// <summary>
        /// The discount.
        /// </summary>
        [JsonProperty("discount", NullValueHandling = NullValueHandling.Ignore)]
        public Discount Discount { get; set; }

        /// <summary>
        /// The quantity the benefit applies to.
        /// </summary>
        [JsonProperty("benefitQuantity", NullValueHandling = NullValueHandling.Ignore)]
        public int? BenefitQuantity { get; set; }

        /// <summary>
        /// How many times a customer can use the benefit.
        /// </summary>
        [JsonProperty("perCustomerUses", NullValueHandling = NullValueHandling.Ignore)]
        public int? PerCustomerUses { get; set; }

        /// <summary>
        /// Whether the promotion stacks with others; see StackingValues.
        /// </summary>
        [JsonProperty("stacking", NullValueHandling = NullValueHandling.Ignore)]
        public string Stacking { get; set; }

        /// <summary>
        /// Additional benefit tiers.
        /// </summary>
        [JsonProperty("additionalTiers", NullValueHandling = NullValueHandling.Ignore)]
        public IList<BenefitTier> AdditionalTiers { get; set; }
    }

    /// <summary>
    /// Documented values of PromotionBenefit.Stacking.
    /// </summary>
    public static class StackingValues
    {
        public const string Allowed = "ALLOWED";
        public const string NotAllowed = "NOT_ALLOWED";
    }
}
