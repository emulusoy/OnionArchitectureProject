using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnionArchitectureProject.Application.Features.CQRS.Commands.CategoryCommands;
using OnionArchitectureProject.Persistence.Context;

namespace OnionArchitectureProject.Application.Features.CQRS.Handlers.CategoryHandlers
{
    public class RemoveCategoryCommandHandler
    {
        private readonly DemoContext _context;

        public RemoveCategoryCommandHandler(DemoContext context)
        {
            _context = context;
        }
        public async Task Handle(RemoveCategoryCommand command)
        {
         var values=await _context.Categories.FindAsync(command.CategoryId);
            _context.Categories.Remove(values);
            await _context.SaveChangesAsync();
        }
    }
}
