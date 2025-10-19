// WeekendSurchargeRule.cs (in plugin project that references UstaPlatform.Domain and UstaPlatform.Pricing)
using System;
using UstaPlatform.Domain;
using UstaPlatform.Pricing;

public class WeekendSurchargeRule : IPricingRule
{
    public string Name => "Weekend Surcharge +10%";

    public decimal Apply(decimal currentPrice, WorkOrder workOrder)
    {
        var day = workOrder.ScheduledDate; // DateOnly
        // إذا كان يوم السبت أو الأحد — إضافة 10%
        var dow = day.DayOfWeek;
        if (dow == DayOfWeek.Saturday || dow == DayOfWeek.Sunday)
        {
            return currentPrice * 1.10m;
        }
        return currentPrice;
    }
}
