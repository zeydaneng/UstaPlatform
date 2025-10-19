// IWorkOrderRepository.cs
using System;
using System.Collections.Generic;
using UstaPlatform.Domain;

namespace UstaPlatform.Infrastructure
{
    public interface IWorkOrderRepository
    {
        void Add(WorkOrder workOrder);
        IEnumerable<WorkOrder> GetAll();
        IEnumerable<WorkOrder> GetByUsta(Guid ustaId);
    }
}
