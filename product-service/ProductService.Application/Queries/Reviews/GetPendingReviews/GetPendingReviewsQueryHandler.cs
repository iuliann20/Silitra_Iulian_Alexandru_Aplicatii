using ProductService.Application.Abstractions.Messaging;
using ProductService.Domain.Contracts.Responses;
using ProductService.Domain.Enums;
using ProductService.Domain.Repositories;
using ProductService.Domain.Shared;

namespace ProductService.Application.Queries.Reviews.GetPendingReviews
{
    public sealed class GetPendingReviewsQueryHandler : IQueryHandler<GetPendingReviewsQuery, IReadOnlyList<ReviewAdminDto>>
    {
        private readonly IProductReviewRepository _reviews;

        public GetPendingReviewsQueryHandler(IProductReviewRepository reviews)
        {
            _reviews = reviews;
        }

        public async Task<Result<IReadOnlyList<ReviewAdminDto>>> Handle(GetPendingReviewsQuery request, CancellationToken cancellationToken)
        {
            var items = await _reviews.ListPendingReviewsAsync(cancellationToken);

            return items.Select(x => new ReviewAdminDto
            {
                Id = x.Id,
                Rating = x.Rating,
                Comment = x.Comment,
                CreatedAtUtc = x.CreatedAtUtc,
                ProductId = x.ProductId,
                Approved = x.Status == ReviewStatus.Pending ? false : true
            }).ToList();
        }
    }
}
