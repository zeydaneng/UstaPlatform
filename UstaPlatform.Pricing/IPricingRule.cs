// IPricingRule.cs
using UstaPlatform.Domain;

namespace UstaPlatform.Pricing
{
    public interface IPricingRule
    {
        // يأخذ السعر الحالي وWorkOrder ويعيد السعر بعد تطبيق القاعدة
        decimal Apply(decimal currentPrice, WorkOrder workOrder);
        string Name { get; }
    }
}
