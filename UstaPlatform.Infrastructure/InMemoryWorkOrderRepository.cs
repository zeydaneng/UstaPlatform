// InMemoryWorkOrderRepository.cs
using System;
using System.Collections.Generic;
using System.Linq;
using UstaPlatform.Domain;

namespace UstaPlatform.Infrastructure
{
    public class InMemoryWorkOrderRepository : IWorkOrderRepository
    {
        private readonly List<WorkOrder> _list = new();

        public void Add(WorkOrder workOrder) => _list.Add(workOrder);

        public IEnumerable<WorkOrder> GetAll() => _list;

        public IEnumerable<WorkOrder> GetByUsta(Guid ustaId) => _list.Where(w => w.AssignedUsta?.Id == ustaId);
    }
}
