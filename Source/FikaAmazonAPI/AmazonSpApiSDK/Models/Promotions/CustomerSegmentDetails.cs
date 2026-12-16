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
    /// Details of a customer segment.
    /// </summary>
    public class CustomerSegmentDetails
    {
        /// <summary>
        /// Details of a brand segment.
        /// </summary>
        [JsonProperty("brandSegmentDetails", NullValueHandling = NullValueHandling.Ignore)]
        public BrandSegmentDetails BrandSegmentDetails { get; set; }
    }
}
