using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnionArchitectureProject.Application.Features.CQRS.Commands.CategoryCommands;
using OnionArchitectureProject.Domain.Entities;
using OnionArchitectureProject.Persistence.Context;

namespace OnionArchitectureProject.Application.Features.CQRS.Handlers.CategoryHandlers
{
    public class CreateCategoryCommandHandler
    {
        private readonly DemoContext _context;

        public CreateCategoryCommandHandler(DemoContext context)
        {
            _context = context;
        }
        public async Task Handle(CreateCategoryCommand command)
        {
            await _context.Categories.AddAsync(new Category
            {
                CategoryName = command.CategoryName
            });
            await _context.SaveChangesAsync();
        }
    }
}
