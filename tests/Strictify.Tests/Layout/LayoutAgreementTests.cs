using Xunit;

namespace Strictify.Tests.Layout;

public sealed class LayoutAgreementTests
{
    [Theory]
    [InlineData(
        """
        public async Task<bool> Includes(Guid id) => await
            posts.Post(id)
                .Match(post => post.OwnerId == ownerId, _ => false);
        """
    )]
    [InlineData(
        """
        public async Task<Order[]> Overdue() => await
            orders
                .Matching(
                    new IsOverdue(
                        clock.Today()
                    )
                ).ToListAsync();
        """
    )]
    [InlineData(
        """
        public IPosts Composed() =>
            new CachedPosts(                  // answers again with what it read before
                new SpamCheckingPosts(        // throws at a post that reads as spam
                    new PostgresPosts(connection),
                    rules
                )
            );
        """
    )]
    [InlineData(
        """
        public async Task Paid(IPayment payment) =>
            await new Retrying(
                payment
            ).Run();
        """,
        "STRICT2004"
    )]
    [InlineData(
        """
        public async Task Paid(IPayment payment) => await
            new Retrying(
                payment
            ).Run();
        """
    )]
    [InlineData(
        """
        public async Task Paid(IPayment payment) => await
            new Retrying(
                payment
            )
                .Run();
        """,
        "STRICT2006"
    )]
    [InlineData(
        """
        public int Drafts() =>
            posts.Where(post => {
                return post.IsDraft;
            })
        .Count();
        """,
        "STRICT2006"
    )]
    [InlineData(
        """
        public int Drafts() =>
            posts.Where(post => {
                return post.IsDraft;
            })
            // the drafts alone
            .Count();
        """,
        "STRICT2002"
    )]
    [InlineData(
        """
        public decimal Total(Guid id) =>
            orders.Invoice(id)
                .Lines
                .Where(line =>
                    line.Tags.Any(tag =>
                        rules.Contains(
                            tag.Name()
                                .Trim()
                        )
                    )
                ).Sum(line => line.Total) > 0
                    ? orders.Invoice(id)
                        .Total
                    : 0m;
        """
    )]
    [InlineData(
        """"
        public void Show()
        {
            foreach (var line in
                orders.Invoice(id)
                    .Lines()
            )
                Console.WriteLine(
                    $"{line.Total().Rounded()}",
                    texts.Of(
                        """
                        Total
                        """
                    )
                );
        }
        """"
    )]
    [InlineData(
        """
        public string? Author(Guid id) =>
            posts
                .Find(
                    id.ToString()
                        .Trim()
                )?.Author()
                ?.Trim();
        """
    )]
    public void Rules_AgreeOnWhatTheyReport(string member, params string[] ids) =>
        Assert.Equal(
            ids,
            new PackagedRules()
                .Where(rule => rule.SupportedDiagnostics[0].Id.StartsWith("STRICT200"))
                .SelectMany(rule => new ReportedIds(rule, $"public class Shop\n{{\n{member}\n}}"))
                .Where(id => id.StartsWith("STRICT"))
        );
}
