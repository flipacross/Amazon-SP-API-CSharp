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
    /// The items a promotion applies to.
    /// </summary>
    public class Selection
    {
        /// <summary>
        /// The selection id. Absent on a CATALOG selection.
        /// </summary>
        [JsonProperty("selectionId", NullValueHandling = NullValueHandling.Ignore)]
        public string SelectionId { get; set; }

        /// <summary>
        /// The selection revision. Absent on a CATALOG selection.
        /// </summary>
        [JsonProperty("revisionId", NullValueHandling = NullValueHandling.Ignore)]
        public int? RevisionId { get; set; }

        /// <summary>
        /// The selection type; see SelectionTypeValues.
        /// </summary>
        [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
        public string Type { get; set; }

        /// <summary>
        /// The selection details, present when SELECTION is requested and the selection has any.
        /// </summary>
        [JsonProperty("selectionDetails", NullValueHandling = NullValueHandling.Ignore)]
        public SelectionDetails SelectionDetails { get; set; }
    }

    /// <summary>
    /// Documented values of Selection.Type.
    /// </summary>
    public static class SelectionTypeValues
    {
        public const string Catalog = "CATALOG";
        public const string Items = "ITEMS";
    }
}
