using FikaAmazonAPI.AmazonSpApiSDK.Models.Promotions;
using FikaAmazonAPI.Parameter.Promotions;

namespace FikaAmazonAPI.SampleCode;

public class PromotionsSample
{
    AmazonConnection amazonConnection;

    public PromotionsSample(AmazonConnection amazonConnection)
    {
        this.amazonConnection = amazonConnection;
    }

    public void SearchPromotions()
    {
        // Reads every page and returns a flat list.
        var promotions = amazonConnection.Promotions.SearchPromotions(new ParameterSearchPromotions
        {
            MarketplaceIds = new List<string> { "ATVPDKIKX0DER" },
            Statuses = new List<string> { PromotionStatusValues.Running, PromotionStatusValues.Upcoming },
            Limit = 50
        });
    }

    public void SearchPromotionsOnePage()
    {
        // ONLY USE THIS SAMPLE IF YOU NEED TO READ ONE PAGE AT A TIME.
        var parameter = new ParameterSearchPromotions { MarketplaceIds = new List<string> { "ATVPDKIKX0DER" }, Limit = 10 };
        var page = amazonConnection.Promotions.SearchPromotionsByNextToken(parameter);

        if (!string.IsNullOrEmpty(page.Pagination?.NextToken))
        {
            parameter.PaginationToken = page.Pagination.NextToken;
            var nextPage = amazonConnection.Promotions.SearchPromotionsByNextToken(parameter);
        }
    }

    public void GetPromotionWithSelection()
    {
        // The response is the promotion object itself. A CATALOG selection has no selection details.
        var promotion = amazonConnection.Promotions.GetPromotion("PROMOTION_ID", new ParameterGetPromotion
        {
            IncludedData = new List<string> { PromotionIncludedDataValues.Selection, PromotionIncludedDataValues.Issues }
        });
    }

    public void GetSelectionPage()
    {
        var selection = amazonConnection.Promotions.GetSelectionByNextToken("PROMOTION_ID", "SELECTION_ID", new ParameterGetSelection
        {
            RevisionId = 1,
            Limit = 100
        });
        var items = selection.Selection?.SelectionDetails?.Items;
    }
}
