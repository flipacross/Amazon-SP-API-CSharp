using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using FikaAmazonAPI.AmazonSpApiSDK.Models.Promotions;
using FikaAmazonAPI.Parameter.Promotions;
using FikaAmazonAPI.Utils;

using Microsoft.Extensions.Logging;

using Method = FikaAmazonAPI.RestSharp.Method;

namespace FikaAmazonAPI.Services
{
    /// <summary>
    /// Selling Partner API for Promotions v2025-12-01. Reads a store's promotions and their selections.
    /// </summary>
    public class PromotionService : RequestService
    {
        public PromotionService(AmazonCredential amazonCredential, ILoggerFactory loggerFactory) : base(amazonCredential, loggerFactory)
        {
        }

        #region SearchPromotions

        /// <summary>
        /// Reads every page of searchPromotions.
        /// </summary>
        public IList<Promotion> SearchPromotions(ParameterSearchPromotions parameter) =>
            Task.Run(() => SearchPromotionsAsync(parameter)).ConfigureAwait(false).GetAwaiter().GetResult();

        public async Task<IList<Promotion>> SearchPromotionsAsync(ParameterSearchPromotions parameter, CancellationToken ct = default)
        {
            if (parameter == null)
                throw new ArgumentNullException(nameof(parameter));

            var list = new List<Promotion>();
            var callerToken = parameter.PaginationToken;
            try
            {
                string previousToken = null;
                do
                {
                    var page = await SearchPromotionsByNextTokenAsync(parameter, ct);
                    if (page?.Promotions != null)
                        list.AddRange(page.Promotions);

                    var nextToken = page?.Pagination?.NextToken;
                    if (!string.IsNullOrEmpty(nextToken) && (nextToken == previousToken || nextToken == parameter.PaginationToken))
                        throw new InvalidOperationException("searchPromotions returned the same pagination token twice in a row.");

                    previousToken = nextToken;
                    parameter.PaginationToken = nextToken;
                }
                while (!string.IsNullOrEmpty(parameter.PaginationToken));
            }
            finally
            {
                // The caller's object must look the same after the call.
                parameter.PaginationToken = callerToken;
            }

            return list;
        }

        /// <summary>
        /// Reads one page of searchPromotions; set <see cref="ParameterSearchPromotions.PaginationToken"/> for the next one.
        /// </summary>
        public SearchPromotionsResponse SearchPromotionsByNextToken(ParameterSearchPromotions parameter) =>
            Task.Run(() => SearchPromotionsByNextTokenAsync(parameter)).ConfigureAwait(false).GetAwaiter().GetResult();

        public async Task<SearchPromotionsResponse> SearchPromotionsByNextTokenAsync(ParameterSearchPromotions parameter, CancellationToken ct = default)
        {
            if (parameter == null)
                throw new ArgumentNullException(nameof(parameter));
            ValidateLimit(parameter.Limit);

            await CreateAuthorizedRequestAsync(PromotionsApiUrls.Promotions, Method.Get, parameter.getParameters(), parameter: parameter, cancellationToken: ct);
            return await ExecuteRequestAsync<SearchPromotionsResponse>(RateLimitType.Promotions_SearchPromotions, ct);
        }

        #endregion

        #region GetPromotion

        public Promotion GetPromotion(string promotionId, ParameterGetPromotion parameter = null) =>
            Task.Run(() => GetPromotionAsync(promotionId, parameter)).ConfigureAwait(false).GetAwaiter().GetResult();

        /// <summary>
        /// Reads one promotion. The response is the promotion object itself.
        /// </summary>
        public async Task<Promotion> GetPromotionAsync(string promotionId, ParameterGetPromotion parameter = null, CancellationToken ct = default)
        {
            ValidateId(promotionId, nameof(promotionId));
            parameter ??= new ParameterGetPromotion();

            await CreateAuthorizedRequestAsync(PromotionsApiUrls.Promotion(promotionId), Method.Get, parameter.getParameters(), parameter: parameter, cancellationToken: ct);
            return await ExecuteRequestAsync<Promotion>(RateLimitType.Promotions_GetPromotion, ct);
        }

        #endregion

        #region GetSelection

        public GetSelectionResponse GetSelectionByNextToken(string promotionId, string selectionId, ParameterGetSelection parameter) =>
            Task.Run(() => GetSelectionByNextTokenAsync(promotionId, selectionId, parameter)).ConfigureAwait(false).GetAwaiter().GetResult();

        /// <summary>
        /// Reads one page of a selection's items; set <see cref="ParameterGetSelection.PaginationToken"/> for the next one.
        /// </summary>
        public async Task<GetSelectionResponse> GetSelectionByNextTokenAsync(string promotionId, string selectionId, ParameterGetSelection parameter, CancellationToken ct = default)
        {
            ValidateId(promotionId, nameof(promotionId));
            ValidateId(selectionId, nameof(selectionId));
            if (parameter == null)
                throw new ArgumentNullException(nameof(parameter));
            ValidateLimit(parameter.Limit);

            await CreateAuthorizedRequestAsync(PromotionsApiUrls.Selection(promotionId, selectionId), Method.Get, parameter.getParameters(), parameter: parameter, cancellationToken: ct);
            return await ExecuteRequestAsync<GetSelectionResponse>(RateLimitType.Promotions_GetSelection, ct);
        }

        #endregion

        private static void ValidateLimit(int? limit)
        {
            if (limit.HasValue && (limit.Value < 1 || limit.Value > 100))
                throw new ArgumentOutOfRangeException(nameof(limit), limit.Value, "Limit must be between 1 and 100.");
        }

        private static void ValidateId(string value, string name)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(name + " is required", name);
        }
    }
}
