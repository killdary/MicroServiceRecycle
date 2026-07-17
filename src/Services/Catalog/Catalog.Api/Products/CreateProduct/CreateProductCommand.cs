using BuildingBlocks.CQRS;
using Catalog.Api.Models;

namespace Catalog.Api.Products.CreateProduct
{
  public record CreateProductCommand(string Name, List<string> Category, string Description, string ImageFile, decimal Price)
      : ICommand<CreateProductResult>;
  public record CreateProductResult(Guid Id);

  internal class CreateProductCommandHandler : ICommandHandler<CreateProductCommand, CreateProductResult>
  {
    public async Task<CreateProductResult> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
      // CreateProduct Product entity from command object
      var product = new Product
      {
        Category = command.Category,
        Description = command.Description,
        ImageFile = command.ImageFile,
        Name = command.Name,
        Price = command.Price
      };

      // save to database
      // return CreateProductresuult result

      return new CreateProductResult(Guid.NewGuid());
    }
  }
}