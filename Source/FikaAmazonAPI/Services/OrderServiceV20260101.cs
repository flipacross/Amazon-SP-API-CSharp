using FikaAmazonAPI.AmazonSpApiSDK.Models.OrdersV20260101;
using FikaAmazonAPI.Parameter.Order.V20260101;
using FikaAmazonAPI.Utils;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace FikaAmazonAPI.Services
{
    public class OrderServiceV20260101 : RequestService
    {
        public OrderServiceV20260101(AmazonCredential amazonCredential, ILoggerFactory? loggerFactory) : base(amazonCredential, loggerFactory)
        {

        }

        #region SearchOrders

        public List<Order> SearchOrders(ParameterSearchOrders parameterSearchOrders) =>
            Task.Run(() => SearchOrdersAsync(parameterSearchOrders)).ConfigureAwait(false).GetAwaiter().GetResult();

        public async Task<List<Order>> SearchOrdersAsync(ParameterSearchOrders parameterSearchOrders, CancellationToken cancellationToken = default)
        {
            if (parameterSearchOrders.MarketplaceIds == null || parameterSearchOrders.MarketplaceIds.Count == 0)
            {
                parameterSearchOrders.MarketplaceIds = new List<string>
                {
                    AmazonCredential.MarketPlace.ID
                };
            }

            var parameter = parameterSearchOrders.getParameters();
            await CreateAuthorizedRequestAsync(OrdersApiUrls.SearchOrdersV20260101, RestSharp.Method.Get, parameter, cancellationToken: cancellationToken);

            List<Order> list = new List<Order>();

            var response = await ExecuteRequestAsync<SearchOrdersResponse>(RateLimitType.OrderV20260101_SearchOrders, cancellationToken);
            list.AddRange(response.Orders);

            var totalPages = 1;
            if (response.Pagination != null && !string.IsNullOrEmpty(response.Pagination.NextToken))
            {
                var nextToken = response.Pagination.NextToken;
                while (!string.IsNullOrEmpty(nextToken) && (!parameterSearchOrders.MaxNumberOfPages.HasValue || totalPages < parameterSearchOrders.MaxNumberOfPages.Value))
                {
                    parameterSearchOrders.PaginationToken = nextToken;
                    var getNextPage = await SearchOrdersByNextTokenAsync(parameterSearchOrders, cancellationToken);
                    list.AddRange(getNextPage.Orders);
                    nextToken = getNextPage.Pagination?.NextToken;
                    totalPages++;
                }
            }

            return list;
        }

        public SearchOrdersResponse SearchOrdersByNextToken(ParameterSearchOrders parameterSearchOrders) =>
            Task.Run(() => SearchOrdersByNextTokenAsync(parameterSearchOrders)).ConfigureAwait(false).GetAwaiter().GetResult();

        public async Task<SearchOrdersResponse> SearchOrdersByNextTokenAsync(ParameterSearchOrders parameterSearchOrders, CancellationToken cancellationToken = default)
        {
            var parameter = parameterSearchOrders.getParameters();

            await CreateAuthorizedRequestAsync(OrdersApiUrls.SearchOrdersV20260101, RestSharp.Method.Get, parameter, cancellationToken: cancellationToken);
            return await ExecuteRequestAsync<SearchOrdersResponse>(RateLimitType.OrderV20260101_SearchOrders, cancellationToken);
        }

        #endregion

        #region GetOrder
        public Order GetOrder(ParameterGetOrder parameter) =>
            Task.Run(() => GetOrderAsync(parameter)).ConfigureAwait(false).GetAwaiter().GetResult();

        public async Task<Order> GetOrderAsync(ParameterGetOrder parameterGetOrder, CancellationToken cancellationToken = default)
        {
            var parameter = parameterGetOrder.getParameters();
            await CreateAuthorizedRequestAsync(OrdersApiUrls.GetOrderV20260101(parameterGetOrder.OrderId), RestSharp.Method.Get, parameter, cancellationToken: cancellationToken);
            var response = await ExecuteRequestAsync<GetOrderResponse>(RateLimitType.OrderV20260101_GetOrder, cancellationToken);

            if (response != null && response.Order != null)
                return response.Order;
            else return null;
        }

        #endregion

        #region CancelOrder

        /// <summary>
        /// Asks Amazon to cancel the whole seller-fulfilled, unshipped order (partial cancellations are not supported).
        /// Returning means Amazon accepted the request (202, also for an order that is already canceled), not that the order
        /// is canceled: read the order or its ORDER_CHANGE notification for that. An order that is not eligible answers 400.
        /// </summary>
        public bool CancelOrder(string orderId, CancelReasonCodeEnum cancelReasonCode) =>
            Task.Run(() => CancelOrderAsync(orderId, cancelReasonCode)).ConfigureAwait(false).GetAwaiter().GetResult();

        /// <inheritdoc cref="CancelOrder"/>
        public async Task<bool> CancelOrderAsync(string orderId, CancelReasonCodeEnum cancelReasonCode, CancellationToken cancellationToken = default)
        {
            await CreateAuthorizedRequestAsync(OrdersApiUrls.CancelOrderV20260101(orderId), RestSharp.Method.Put,
                postJsonObj: new CancelOrderRequest(cancelReasonCode), cancellationToken: cancellationToken);
            await ExecuteRequestAsync<AmazonSpApiSDK.Models.Orders.NoContentResult>(RateLimitType.OrderV20260101_CancelOrder, cancellationToken);
            return true;
        }

        #endregion
    }
}
