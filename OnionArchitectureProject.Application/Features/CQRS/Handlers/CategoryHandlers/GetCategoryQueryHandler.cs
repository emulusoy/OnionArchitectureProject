using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OnionArchitectureProject.Application.Features.CQRS.Results.CategoryResults;
using OnionArchitectureProject.Persistence.Context;

namespace OnionArchitectureProject.Application.Features.CQRS.Handlers.CategoryHandlers
{
    public class GetCategoryQueryHandler
    {
        private readonly DemoContext _context;

        public GetCategoryQueryHandler(DemoContext context)
        {
            _context = context;
        }
        
        public async Task<List<GetCategoryQueryResult>> Handle()
        {
            var values = await _context.Categories.ToListAsync();
            return values.Select(c => new GetCategoryQueryResult
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName
            }).ToList();
               
        }
    }
}
