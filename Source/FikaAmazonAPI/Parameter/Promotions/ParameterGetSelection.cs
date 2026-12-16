using System.Collections.Generic;
using FikaAmazonAPI.Search;

namespace FikaAmazonAPI.Parameter.Promotions
{
    /// <summary>
    /// Parameters for getSelection.
    /// </summary>
    [CamelCase]
    public class ParameterGetSelection : ParameterBased
    {
        /// <summary>
        /// The selection revision, from the promotion's Selection.RevisionId. Required by Amazon.
        /// </summary>
        public int RevisionId { get; set; }

        public int? Limit { get; set; }

        /// <summary>
        /// The token of the next page.
        /// </summary>
        public string PaginationToken { get; set; }

        /// <summary>
        /// Datasets to include; Amazon allows only PromotionIncludedDataValues.Issues (ISSUES) here.
        /// </summary>
        public IList<string> IncludedData { get; set; }
    }
}
