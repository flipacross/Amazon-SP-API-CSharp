using FikaAmazonAPI.Search;

namespace FikaAmazonAPI.Parameter.Promotions
{
    /// <summary>
    /// Parameters for getSelection. The 2025-12-01 model defines no marketplace query parameter, so
    /// MarketplaceId is carried for the caller's bookkeeping and is not sent.
    /// </summary>
    [CamelCase]
    public class ParameterGetSelection : ParameterBased
    {
        [IgnoreToAddParameter]
        public string MarketplaceId { get; set; }

        /// <summary>
        /// The selection revision, from the promotion's Selection.RevisionId. Required by Amazon.
        /// </summary>
        public int RevisionId { get; set; }

        public int? Limit { get; set; }

        /// <summary>
        /// The token of the next page.
        /// </summary>
        public string PaginationToken { get; set; }
    }
}
