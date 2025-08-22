using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnionArchitectureProject.Application.Features.CQRS.Commands.CategoryCommands;
using OnionArchitectureProject.Persistence.Context;

namespace OnionArchitectureProject.Application.Features.CQRS.Handlers.CategoryHandlers
{
    public class UpdateCategoryCommandHandler
    {
        private readonly DemoContext _context;

        public UpdateCategoryCommandHandler(DemoContext context)
        {
            _context = context;
        }
        public async Task Handle(UpdateCategoryCommand command)
        {

            var values=await _context.Categories.FindAsync(command.CategoryId);
            values.CategoryName = command.CategoryName;
            await _context.SaveChangesAsync();
        }
    }
}
