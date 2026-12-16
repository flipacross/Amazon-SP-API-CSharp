using System.Collections.Generic;
using FikaAmazonAPI.Search;

namespace FikaAmazonAPI.Parameter.Promotions
{
    /// <summary>
    /// Parameters for getPromotion.
    /// </summary>
    [CamelCase]
    public class ParameterGetPromotion : ParameterBased
    {
        /// <summary>
        /// Datasets to include; see PromotionIncludedDataValues (ISSUES, SELECTION, CUSTOMER_SEGMENTS).
        /// </summary>
        public IList<string> IncludedData { get; set; }
    }
}
