using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System.Runtime.Serialization;

namespace FikaAmazonAPI.AmazonSpApiSDK.Models.OrdersV20260101
{
    /// <summary>
    /// Why an order is canceled (cancelOrder). It is only sent, so it keeps the strict converter:
    /// a value the API does not know must fail here instead of reaching Amazon.
    /// </summary>
    [JsonConverter(typeof(StringEnumConverter))]
    public enum CancelReasonCodeEnum
    {
        /// <summary>
        /// Cancellation due to insufficient stock.
        /// </summary>
        [EnumMember(Value = "NO_INVENTORY")]
        NO_INVENTORY = 1,

        /// <summary>
        /// Cancellation requested by the customer.
        /// </summary>
        [EnumMember(Value = "BUYER_CANCELLED")]
        BUYER_CANCELLED = 2,

        /// <summary>
        /// Cancellation due to invalid or inaccessible delivery address.
        /// </summary>
        [EnumMember(Value = "SHIPPING_ADDRESS_UNDELIVERABLE")]
        SHIPPING_ADDRESS_UNDELIVERABLE = 3,

        /// <summary>
        /// Cancellation for product exchange purposes.
        /// </summary>
        [EnumMember(Value = "CUSTOMER_EXCHANGE")]
        CUSTOMER_EXCHANGE = 4,

        /// <summary>
        /// Cancellation due to incorrect product pricing.
        /// </summary>
        [EnumMember(Value = "PRICING_ERROR")]
        PRICING_ERROR = 5,
    }
}
