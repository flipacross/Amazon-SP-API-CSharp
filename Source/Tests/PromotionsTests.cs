using FikaAmazonAPI.AmazonSpApiSDK.Models.Promotions;
using FikaAmazonAPI.Parameter.Promotions;
using FikaAmazonAPI.Search;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Tests
{
    [TestFixture]
    public class PromotionsTests
    {
        // Live responses from a real store (ids and the claim code value are placeholders), plus one synthetic
        // promotion with a status Amazon does not document and the synthetic next token.
        private static string ReadFixture(string name) =>
            File.ReadAllText(Path.Combine(TestContext.CurrentContext.TestDirectory, "Fixtures", "Promotions", name));

        private const string PromotionAId = "037b9f28-293c-4be4-94c1-b4be7e2853d7";
        private const string PromotionBId = "15b15d2c-9057-4843-93ff-9cfb4a9e3cb1";

        [Test]
        public void SearchPromotionsResponse_DeserialisesElitePromotions()
        {
            var response = JsonConvert.DeserializeObject<SearchPromotionsResponse>(ReadFixture("search-page.json"))!;

            var a = response.Promotions.Single(p => p.PromotionId == PromotionAId);
            Assert.That(a.Status, Is.EqualTo("RUNNING"));
            Assert.That(a.PromotionType, Is.EqualTo("BASKET_BUILDING"));
            Assert.That(a.PurchaseRequirements.Condition.AmountThreshold.Type, Is.EqualTo("AT_LEAST"));
            Assert.That(a.PurchaseRequirements.Condition.AmountThreshold.Currency.Amount, Is.EqualTo(2.0m));
            Assert.That(a.Benefit.Discount.PercentOff, Is.EqualTo(5.0m));
            Assert.That(a.Budget.Value, Is.EqualTo(99999.0m));
            Assert.That(a.Budget.Type, Is.EqualTo("AMOUNT"));
            Assert.That(a.Benefit.Stacking, Is.EqualTo("NOT_ALLOWED"));
            Assert.That(a.Schedule.StartDate, Is.EqualTo(new DateTime(2026, 11, 13, 8, 0, 0, DateTimeKind.Utc)));
            Assert.That(a.Selection.Type, Is.EqualTo("CATALOG"));
            Assert.That(a.Selection.SelectionId, Is.Null);

            var b = response.Promotions.Single(p => p.PromotionId == PromotionBId);
            Assert.That(b.PurchaseRequirements.Condition.QuantityThreshold.Quantity, Is.EqualTo(2));

            var claimCode = response.Promotions.Select(p => p.PurchaseRequirements?.ClaimCode).Single(c => c != null)!;
            Assert.That(claimCode.Type, Is.EqualTo("GROUP"));

            Assert.That(response.Promotions.Any(p => p.Status == "SOMETHING_NEW"), Is.True);
            Assert.That(response.Pagination.NextToken, Is.EqualTo("synthetic-next-token"));
        }

        [Test]
        public void Promotion_DeserialisesCatalogWithoutSelectionDetails()
        {
            var promotion = JsonConvert.DeserializeObject<Promotion>(ReadFixture("get-catalog-promotion-a.json"))!;

            Assert.That(promotion.PromotionId, Is.EqualTo(PromotionAId));
            Assert.That(promotion.Selection.Type, Is.EqualTo("CATALOG"));
            Assert.That(promotion.Selection.SelectionDetails, Is.Null);
        }

        [Test]
        public void Promotion_KeepsFieldsAmazonAddsLater()
        {
            var promotion = JsonConvert.DeserializeObject<Promotion>(@"{""promotionId"": ""p"", ""status"": ""RUNNING"", ""newField"": {""a"": 1}}")!;

            var roundTripped = JObject.Parse(JsonConvert.SerializeObject(promotion));

            Assert.That(roundTripped["newField"]!["a"]!.Value<int>(), Is.EqualTo(1));
            Assert.That(roundTripped["status"]!.Value<string>(), Is.EqualTo("RUNNING"));
        }

        private static Dictionary<string, string> Params(ParameterBased p) =>
            p.getParameters().ToDictionary(x => x.Key, x => x.Value);

        [Test]
        public void ParameterSearchPromotions_SendsMarketplaceIdsAndCommaSeparatedLists()
        {
            var parameters = Params(new ParameterSearchPromotions
            {
                MarketplaceIds = new List<string> { "A2EUQ1WTGCTBG2", "ATVPDKIKX0DER" },
                Statuses = new List<string> { "RUNNING", "UPCOMING" },
                Limit = 50,
                IncludedData = new List<string> { "ISSUES", "CUSTOMER_SEGMENTS" },
            });

            Assert.That(parameters["marketplaceIds"], Is.EqualTo("A2EUQ1WTGCTBG2,ATVPDKIKX0DER"));
            Assert.That(parameters["statuses"], Is.EqualTo("RUNNING,UPCOMING"));
            Assert.That(parameters["includedData"], Is.EqualTo("ISSUES,CUSTOMER_SEGMENTS"));
            Assert.That(parameters["limit"], Is.EqualTo("50"));
        }

        [Test]
        public void ParameterGetSelection_SendsRevisionAndIncludedData()
        {
            var parameters = Params(new ParameterGetSelection
            {
                RevisionId = 3,
                IncludedData = new List<string> { PromotionIncludedDataValues.Issues },
            });

            Assert.That(parameters["revisionId"], Is.EqualTo("3"));
            Assert.That(parameters["includedData"], Is.EqualTo("ISSUES"));
        }

        [Test]
        public void ParameterSearchPromotions_SendsDatesAsUtc()
        {
            var local = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Local);

            var parameters = Params(new ParameterSearchPromotions
            {
                UpdateDateAfter = local,
                StartDateAfter = new DateTime(2026, 12, 1, 5, 0, 0, DateTimeKind.Unspecified),
                EndDateAfter = new DateTime(2026, 12, 2, 0, 0, 0, DateTimeKind.Utc),
            });

            Assert.That(parameters["updateDateAfter"], Is.EqualTo(local.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ")));
            Assert.That(parameters["startDateAfter"], Is.EqualTo("2026-12-01T05:00:00.000Z"));
            Assert.That(parameters["endDateAfter"], Is.EqualTo("2026-12-02T00:00:00.000Z"));
        }
    }
}
