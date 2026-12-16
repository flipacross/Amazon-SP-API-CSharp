using System;
using System.Collections.Generic;
using FikaAmazonAPI.Search;

namespace FikaAmazonAPI.Parameter.Promotions
{
    /// <summary>
    /// Parameters for searchPromotions. List values go out comma-separated.
    /// </summary>
    [CamelCase]
    public class ParameterSearchPromotions : ParameterBased
    {
        /// <summary>
        /// The marketplace to read promotions from. Sent as marketplaceIds.
        /// </summary>
        public string MarketplaceId { get; set; }

        /// <summary>
        /// Statuses to return; see PromotionStatusValues.
        /// </summary>
        public IList<string> Statuses { get; set; }

        /// <summary>
        /// Promotion types to return; see PromotionTypeValues.
        /// </summary>
        public IList<string> PromotionTypes { get; set; }

        public DateTime? StartDateAfter { get; set; }
        public DateTime? StartDateBefore { get; set; }
        public DateTime? EndDateAfter { get; set; }
        public DateTime? EndDateBefore { get; set; }

        /// <summary>
        /// Only promotions last modified after this time.
        /// </summary>
        public DateTime? UpdateDateAfter { get; set; }

        /// <summary>
        /// The maximum number of results per page.
        /// </summary>
        public int? Limit { get; set; }

        /// <summary>
        /// The token of the next page; set by SearchPromotionsAsync while it pages.
        /// </summary>
        public string PaginationToken { get; set; }

        /// <summary>
        /// Datasets to include; see PromotionIncludedDataValues (ISSUES, CUSTOMER_SEGMENTS).
        /// </summary>
        public IList<string> IncludedData { get; set; }

        /// <summary>
        /// Which revision to match when filtering.
        /// </summary>
        public string Revision { get; set; }

        public override List<KeyValuePair<string, string>> getParameters()
        {
            // ParameterBased formats dates with a literal "Z", so hand it UTC values and put the caller's back.
            var originals = (StartDateAfter, StartDateBefore, EndDateAfter, EndDateBefore, UpdateDateAfter);
            StartDateAfter = ToUtc(StartDateAfter);
            StartDateBefore = ToUtc(StartDateBefore);
            EndDateAfter = ToUtc(EndDateAfter);
            EndDateBefore = ToUtc(EndDateBefore);
            UpdateDateAfter = ToUtc(UpdateDateAfter);
            List<KeyValuePair<string, string>> parameters;
            try
            {
                parameters = base.getParameters();
            }
            finally
            {
                (StartDateAfter, StartDateBefore, EndDateAfter, EndDateBefore, UpdateDateAfter) = originals;
            }

            var marketplace = parameters.FindIndex(p => p.Key == "marketplaceId");
            if (marketplace >= 0)
                parameters[marketplace] = new KeyValuePair<string, string>("marketplaceIds", parameters[marketplace].Value);
            return parameters;
        }

        private static DateTime? ToUtc(DateTime? value) =>
            !value.HasValue ? value
            : value.Value.Kind == DateTimeKind.Local ? value.Value.ToUniversalTime()
            : DateTime.SpecifyKind(value.Value, DateTimeKind.Utc);
    }
}
