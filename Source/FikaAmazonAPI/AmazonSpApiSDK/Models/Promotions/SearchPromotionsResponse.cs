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
    /// One page of searchPromotions.
    /// </summary>
    public class SearchPromotionsResponse
    {
        /// <summary>
        /// The total number of results.
        /// </summary>
        [JsonProperty("totalResults", NullValueHandling = NullValueHandling.Ignore)]
        public int? TotalResults { get; set; }

        /// <summary>
        /// Pagination; NextToken is the pagination token of the next page.
        /// </summary>
        [JsonProperty("pagination", NullValueHandling = NullValueHandling.Ignore)]
        public Pagination Pagination { get; set; }

        /// <summary>
        /// The promotions of this page.
        /// </summary>
        [JsonProperty("promotions", NullValueHandling = NullValueHandling.Ignore)]
        public IList<Promotion> Promotions { get; set; }
    }
}
