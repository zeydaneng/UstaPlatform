// PricingEngine.cs
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UstaPlatform.Domain;

namespace UstaPlatform.Pricing
{
    public class PricingEngine
    {
        private readonly List<IPricingRule> _rules = new();

        public IReadOnlyList<IPricingRule> Rules => _rules.AsReadOnly();

        // تحميل قواعد من مجلد Plugins (DLLs)
        public void LoadRulesFromFolder(string folderPath)
        {
            if (!Directory.Exists(folderPath)) return;

            var dlls = Directory.GetFiles(folderPath, "*.dll", SearchOption.TopDirectoryOnly);
            foreach (var dll in dlls)
            {
                try
                {
                    var asm = Assembly.LoadFrom(dll);
                    var types = asm.GetTypes().Where(t => typeof(IPricingRule).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);
                    foreach (var t in types)
                    {
                        if (Activator.CreateInstance(t) is IPricingRule rule)
                        {
                            _rules.Add(rule);
                        }
                    }
                }
                catch
                {
                    // لو صار خطأ في تحميل DLL، نكمل (يمكن تظهر رسالة في المستقبل إذا أردت)
                }
            }
        }

        // تطبيق القواعد بالتتابع
        public decimal CalculatePrice(decimal basePrice, WorkOrder order)
        {
            decimal price = basePrice;
            foreach (var r in _rules)
            {
                price = r.Apply(price, order);
            }
            return price;
        }
    }
}
