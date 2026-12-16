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
    /// How the promotion is merchandised.
    /// </summary>
    public class Merchandising
    {
        /// <summary>
        /// Whether the promotion is displayed on the website; see DisplayOnWebsiteValues.
        /// </summary>
        [JsonProperty("displayOnWebsite", NullValueHandling = NullValueHandling.Ignore)]
        public string DisplayOnWebsite { get; set; }
    }

    /// <summary>
    /// Documented values of Merchandising.DisplayOnWebsite.
    /// </summary>
    public static class DisplayOnWebsiteValues
    {
        public const string Allowed = "ALLOWED";
        public const string NotAllowed = "NOT_ALLOWED";
    }
}
