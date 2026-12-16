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
    /// The attributes shared by a promotion and its latest revision. Fields Amazon adds later are kept in AdditionalData so they survive a round trip.
    /// </summary>
    public class PromotionRevisionAttributes
    {
        /// <summary>
        /// Promotion-level issues.
        /// </summary>
        [JsonProperty("issues", NullValueHandling = NullValueHandling.Ignore)]
        public IList<PromotionIssue> Issues { get; set; }

        /// <summary>
        /// The title.
        /// </summary>
        [JsonProperty("promotionTitle", NullValueHandling = NullValueHandling.Ignore)]
        public string PromotionTitle { get; set; }

        /// <summary>
        /// The selection.
        /// </summary>
        [JsonProperty("selection", NullValueHandling = NullValueHandling.Ignore)]
        public Selection Selection { get; set; }

        /// <summary>
        /// What the buyer must purchase.
        /// </summary>
        [JsonProperty("purchaseRequirements", NullValueHandling = NullValueHandling.Ignore)]
        public PurchaseRequirements PurchaseRequirements { get; set; }

        /// <summary>
        /// When the promotion runs.
        /// </summary>
        [JsonProperty("schedule", NullValueHandling = NullValueHandling.Ignore)]
        public Schedule Schedule { get; set; }

        /// <summary>
        /// The promotion budget.
        /// </summary>
        [JsonProperty("budget", NullValueHandling = NullValueHandling.Ignore)]
        public Budget Budget { get; set; }

        /// <summary>
        /// Targeted customer segments.
        /// </summary>
        [JsonProperty("customerSegments", NullValueHandling = NullValueHandling.Ignore)]
        public IList<CustomerSegment> CustomerSegments { get; set; }

        /// <summary>
        /// The benefit.
        /// </summary>
        [JsonProperty("benefit", NullValueHandling = NullValueHandling.Ignore)]
        public PromotionBenefit Benefit { get; set; }

        /// <summary>
        /// Merchandising settings.
        /// </summary>
        [JsonProperty("merchandising", NullValueHandling = NullValueHandling.Ignore)]
        public Merchandising Merchandising { get; set; }

        /// <summary>
        /// When the promotion was created.
        /// </summary>
        [JsonConverter(typeof(PromotionUtcDateTimeConverter))]
        [JsonProperty("createdDate", NullValueHandling = NullValueHandling.Ignore)]
        public DateTime? CreatedDate { get; set; }

        /// <summary>
        /// When the promotion was last updated.
        /// </summary>
        [JsonConverter(typeof(PromotionUtcDateTimeConverter))]
        [JsonProperty("lastUpdatedDate", NullValueHandling = NullValueHandling.Ignore)]
        public DateTime? LastUpdatedDate { get; set; }

        /// <summary>
        /// The fee snapshot.
        /// </summary>
        [JsonProperty("feeSnapshot", NullValueHandling = NullValueHandling.Ignore)]
        public PromotionFeeSnapshot FeeSnapshot { get; set; }

        /// <summary>
        /// The marketplace.
        /// </summary>
        [JsonProperty("marketplaceId", NullValueHandling = NullValueHandling.Ignore)]
        public string MarketplaceId { get; set; }

        /// <summary>
        /// The promotion id.
        /// </summary>
        [JsonProperty("promotionId", NullValueHandling = NullValueHandling.Ignore)]
        public string PromotionId { get; set; }

        /// <summary>
        /// The promotion type; see PromotionTypeValues.
        /// </summary>
        [JsonProperty("promotionType", NullValueHandling = NullValueHandling.Ignore)]
        public string PromotionType { get; set; }

        /// <summary>
        /// The coupon type; see CouponTypeValues.
        /// </summary>
        [JsonProperty("couponType", NullValueHandling = NullValueHandling.Ignore)]
        public string CouponType { get; set; }

        /// <summary>
        /// The tracking id.
        /// </summary>
        [JsonProperty("trackingId", NullValueHandling = NullValueHandling.Ignore)]
        public string TrackingId { get; set; }

        /// <summary>
        /// Fields Amazon returns that this model does not know yet.
        /// </summary>
        [JsonExtensionData]
        public IDictionary<string, JToken> AdditionalData { get; set; }
    }

    /// <summary>
    /// Documented values of PromotionType.
    /// </summary>
    public static class PromotionTypeValues
    {
        public const string BasketBuilding = "BASKET_BUILDING";
        public const string Deal = "DEAL";
        public const string PriceDiscount = "PRICE_DISCOUNT";
        public const string Coupon = "COUPON";
    }

    /// <summary>
    /// Documented values of CouponType.
    /// </summary>
    public static class CouponTypeValues
    {
        public const string Standard = "STANDARD";
        public const string SubscribeAndSave = "SUBSCRIBE_AND_SAVE";
        public const string ReorderRewards = "REORDER_REWARDS";
    }
}
