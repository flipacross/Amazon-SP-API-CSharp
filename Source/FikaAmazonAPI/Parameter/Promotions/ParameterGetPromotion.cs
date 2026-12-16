using System.Collections.Generic;
using FikaAmazonAPI.Search;

namespace FikaAmazonAPI.Parameter.Promotions
{
    /// <summary>
    /// Parameters for getPromotion. The 2025-12-01 model defines only includedData and locale as query
    /// parameters, so MarketplaceId and Revision are carried for the caller's bookkeeping and are not sent.
    /// </summary>
    [CamelCase]
    public class ParameterGetPromotion : ParameterBased
    {
        [IgnoreToAddParameter]
        public string MarketplaceId { get; set; }

        /// <summary>
        /// Datasets to include; see PromotionIncludedDataValues (ISSUES, SELECTION, CUSTOMER_SEGMENTS).
        /// </summary>
        public IList<string> IncludedData { get; set; }

        [IgnoreToAddParameter]
        public string Revision { get; set; }
    }
}
