using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Amazon.Runtime.Internal;
using Microsoft.VisualStudio.TestPlatform.ObjectModel.Client;
using MediatR;

using ProjectLib.Data.Model;

namespace ProjectLib.CQRS.Commands
{
    public record InsertClientCommand(Client client) : IRequest<Client>;
    public record UpdateClientCommand(Client client) : IRequest<bool>;
    public record DeleteClientCommand(int id) : IRequest<bool>;

}
