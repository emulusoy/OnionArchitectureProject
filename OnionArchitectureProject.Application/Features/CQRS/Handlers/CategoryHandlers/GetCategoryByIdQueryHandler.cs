
using OnionArchitectureProject.Application.Features.CQRS.Queries.CategoryQueries;
using OnionArchitectureProject.Application.Features.CQRS.Results.CategoryResults;
using OnionArchitectureProject.Persistence.Context;

namespace OnionArchitectureProject.Application.Features.CQRS.Handlers.CategoryHandlers
{
    public class GetCategoryByIdQueryHandler(DemoContext context)
    {
        private readonly DemoContext _context = context;
        public async Task<GetCategoryByIdQueryResult> Handle(GetCategoryByIdQuery query)
        {
            var values = await _context.Categories.FindAsync(query.CategoryId);
            return new GetCategoryByIdQueryResult
            {
                CategoryId = values.CategoryId,
                CategoryName = values.CategoryName
            };
        }
    }
}
