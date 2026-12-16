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
    /// Details of a promotion selection.
    /// </summary>
    public class SelectionDetails
    {
        /// <summary>
        /// Rules that refine the selection.
        /// </summary>
        [JsonProperty("rules", NullValueHandling = NullValueHandling.Ignore)]
        public SelectionRules Rules { get; set; }

        /// <summary>
        /// Item-level issues.
        /// </summary>
        [JsonProperty("issues", NullValueHandling = NullValueHandling.Ignore)]
        public IList<ItemIssue> Issues { get; set; }

        /// <summary>
        /// The selected items.
        /// </summary>
        [JsonProperty("items", NullValueHandling = NullValueHandling.Ignore)]
        public IList<Item> Items { get; set; }

        /// <summary>
        /// Pagination for the items.
        /// </summary>
        [JsonProperty("pagination", NullValueHandling = NullValueHandling.Ignore)]
        public Pagination Pagination { get; set; }
    }
}
