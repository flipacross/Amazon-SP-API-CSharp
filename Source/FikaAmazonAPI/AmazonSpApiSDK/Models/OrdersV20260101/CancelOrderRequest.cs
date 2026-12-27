using System.Runtime.Serialization;

namespace FikaAmazonAPI.AmazonSpApiSDK.Models.OrdersV20260101
{
    /// <summary>
    /// The request body of the cancelOrder operation, which includes the reason for the cancellation.
    /// </summary>
    [DataContract]
    public class CancelOrderRequest
    {
        public CancelOrderRequest(CancelReasonCodeEnum cancelReasonCode)
        {
            CancelReasonCode = cancelReasonCode;
        }

        /// <summary>
        /// The reason code that specifies why the order is being canceled.
        /// </summary>
        [DataMember(Name = "cancelReasonCode", IsRequired = true)]
        public CancelReasonCodeEnum CancelReasonCode { get; }
    }
}
