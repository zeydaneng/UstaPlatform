// WorkOrder.cs
using System;

namespace UstaPlatform.Domain
{
    public class WorkOrder
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public Request Request { get; init; }
        public Usta AssignedUsta { get; set; }
        public decimal Price { get; set; } // السعر النهائي بعد تطبيق القواعد
        public DateOnly ScheduledDate { get; set; }
        public string RouteStopInfo { get; set; } // بيانات التوقف في الـ Route (نص مبسط)

        public WorkOrder(Request request)
        {
            Request = request ?? throw new ArgumentNullException(nameof(request));
            ScheduledDate = request.PreferredDate;
            Price = request.BasePrice;
        }

        public override string ToString() =>
            $"WorkOrder {Id} for {Request.RequestedBy.FullName} assigned to {AssignedUsta?.Name ?? "N/A"}, Price: {Price}, Date: {ScheduledDate}";
    }
}
