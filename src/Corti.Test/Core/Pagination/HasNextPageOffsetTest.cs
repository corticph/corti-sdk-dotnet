using Corti.Core;
using global::System.Net;
using NUnit.Framework;
using SystemTask = global::System.Threading.Tasks.Task;

namespace Corti.Test.Core.Pagination;

[TestFixture(Category = "Pagination")]
public class HasNextPageOffsetTest
{
    [Test]
    public async SystemTask OffsetPagerShouldWorkWithHasNextPage()
    {
        var responses = new List<Response>
        {
            new()
            {
                Data = new() { Items = ["item1", "item2"] },
                HasNext = true,
            },
            new()
            {
                Data = new() { Items = ["item1", "item2"] },
                HasNext = true,
            },
            new()
            {
                Data = new() { Items = ["item1"] },
                HasNext = false,
            },
        }.GetEnumerator();
        Pager<object> pager = await OffsetPager<
            Request,
            object?,
            Response,
            int,
            object?,
            object
        >.CreateInstanceAsync(
            new Request { Pagination = new Pagination { Page = 1 } },
            null,
            (_, _, _) =>
            {
                responses.MoveNext();
                return SystemTask.FromResult(Wrap(responses.Current));
            },
            request => request?.Pagination?.Page ?? 0,
            (request, offset) =>
            {
                request.Pagination ??= new();
                request.Pagination.Page = offset;
            },
            null,
            response => response?.Data?.Items?.ToList(),
            response => response.HasNext
        );

        var pageCounter = 0;
        var itemCounter = 0;
        await foreach (var page in pager.AsPagesAsync())
        {
            pageCounter++;
            itemCounter += page.Items.Count;
        }

        Assert.Multiple(() =>
        {
            Assert.That(pageCounter, Is.EqualTo(3));
            Assert.That(itemCounter, Is.EqualTo(5));
        });
    }

    private class Request
    {
        public Pagination? Pagination { get; set; }
        public int? Limit { get; set; }
    }

    private class Pagination
    {
        public int Page { get; set; }
    }

    private class Response
    {
        public Data? Data { get; set; }
        public bool HasNext { get; set; }
    }

    [TestCase(null, 5, 3, 2, 2, false)]
    [TestCase(null, 5, 0, 2, 2, true)]
    [TestCase(null, null, 0, 3, 2, false)]
    [TestCase(null, null, 0, null, 2, false)]
    [TestCase(null, null, 0, null, 3, true)]
    [TestCase(null, 0, null, 2, 2, true)]
    [TestCase(true, 5, 3, null, 2, true)]
    [TestCase(false, 5, 0, 2, 2, false)]
    [TestCase(null, null, null, null, 0, false)]
    public async SystemTask OffsetPagerUsesMetadataAndEffectivePageSize(
        bool? hasNext,
        int? total,
        int? start,
        int? limit,
        int itemCount,
        bool expected
    )
    {
        var pager = await OffsetPager<
            Request,
            object?,
            Response,
            int,
            object?,
            string
        >.CreateInstanceAsync(
            new Request { Limit = limit },
            null,
            (_, _, _) => SystemTask.FromResult(Wrap(new Response())),
            _ => 0,
            (_, _) => { },
            null,
            _ => Enumerable.Repeat("item", itemCount).ToList(),
            _ => hasNext,
            getTotal: _ => total,
            getStart: _ => start,
            getPageSize: request => request.Limit ?? 3
        );
        Assert.Multiple(() =>
        {
            Assert.That(pager.CurrentPage.Items.Count, Is.EqualTo(itemCount));
            Assert.That(pager.HasNextPage, Is.EqualTo(expected));
        });
    }

    private class Data
    {
        public IEnumerable<string>? Items { get; set; }
    }

    private static WithRawResponse<Response> Wrap(Response response) =>
        new()
        {
            Data = response,
            RawResponse = new RawResponse
            {
                StatusCode = HttpStatusCode.OK,
                Url = new Uri("https://localhost"),
                Headers = default,
            },
        };
}
