using Application.Exceptions;
using Infrastructure;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ServiceRecords.Commands
{
    public class DeleteServiceRecordCommand : IRequest
    {
        public int Id { get; set; }
    }
    public class DeleteServiceRecordCommandHandler : IRequestHandler<DeleteServiceRecordCommand>
    {
        private readonly MaintenanceContext context;

        public DeleteServiceRecordCommandHandler(MaintenanceContext context)
        {
            this.context = context;
        }

        public async Task Handle(DeleteServiceRecordCommand request, CancellationToken cancellationToken)
        {
            var serviceRecord = await context.ServiceRecords.FindAsync([request.Id], cancellationToken);
            if (serviceRecord == null)
            {
                throw new NotFoundException($"Service record {request.Id} does not exist.");
            }

            context.ServiceRecords.Remove(serviceRecord);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
