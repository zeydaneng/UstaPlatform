// Schedule.cs
using System;
using System.Collections.Generic;
using System.Linq;

namespace UstaPlatform.Domain
{
    public class Schedule
    {
        private readonly Dictionary<DateOnly, List<WorkOrder>> _map = new();

        // إضافة WorkOrder لتاريخ معين
        public void Add(WorkOrder workOrder)
        {
            if (workOrder == null) throw new ArgumentNullException(nameof(workOrder));
            var date = workOrder.ScheduledDate;
            if (!_map.ContainsKey(date)) _map[date] = new List<WorkOrder>();
            _map[date].Add(workOrder);
        }

        // Indexer: Schedule[date] => List<WorkOrder>
        public List<WorkOrder> this[DateOnly date]
        {
            get
            {
                if (_map.TryGetValue(date, out var list)) return list;
                return new List<WorkOrder>();
            }
        }

        // استعلام سريع
        public IEnumerable<WorkOrder> GetAll() => _map.Values.SelectMany(x => x);
    }
}
