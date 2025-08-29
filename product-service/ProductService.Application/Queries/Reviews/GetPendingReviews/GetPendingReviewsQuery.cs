using ProductService.Application.Abstractions.Messaging;
using ProductService.Domain.Contracts.Responses;

namespace ProductService.Application.Queries.Reviews.GetPendingReviews
{
    public sealed record GetPendingReviewsQuery(): IQuery<IReadOnlyList<ReviewAdminDto>>;
}
