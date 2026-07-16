using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;

namespace BuildingBlocks.CQRS
{
    public class ICommand: ICommand<Unit>
    {        
    }

    public interface ICommand<out TResponse>: IRequest<TResponse>
    {
        
    }
}