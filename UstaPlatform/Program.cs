// Program.cs (UstaPlatform.App)
using System;
using System.IO;
using UstaPlatform.Domain;
using UstaPlatform.Pricing;
using UstaPlatform.Infrastructure;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== UstaPlatform Demo ===");

        // إعداد بيانات تجريبية
        var citizen = new Citizen("Ahmad Ali", "Main St 12");
        var request = new Request("Fix leaking pipe", DateOnly.FromDateTime(DateTime.Now.AddDays(1)), "Main St 12", "Plumbing", 200m, citizen);

        var u1 = new Usta("Mehmet", "Plumbing") { Rating = 4.8, CurrentLoad = 2 };
        var u2 = new Usta("Ali", "Plumbing") { Rating = 4.4, CurrentLoad = 0 };

        var ustalar = new[] { u1, u2 };

        // اختيار Usta بسيط: الأقل تحميل
        var selected = ChooseLeastLoadedUsta(ustalar, request.RequiredSpecialty);
        Console.WriteLine($"Selected Usta: {selected}");

        // عمل WorkOrder
        var workOrder = new WorkOrder(request) { AssignedUsta = selected };

        // Schedule و Repository
        var schedule = new Schedule();
        schedule.Add(workOrder);

        var repo = new InMemoryWorkOrderRepository();
        repo.Add(workOrder);

        // PricingEngine: تحميل القواعد من مجلد Plugins
        var engine = new PricingEngine();
        var exeFolder = AppDomain.CurrentDomain.BaseDirectory;
        var pluginsFolder = Path.Combine(exeFolder, "Plugins");
        Console.WriteLine($"Loading plugins from: {pluginsFolder}");
        engine.LoadRulesFromFolder(pluginsFolder);

        Console.WriteLine("Loaded rules:");
        foreach (var r in engine.Rules) Console.WriteLine($" - {r.Name}");

        // حساب السعر
        var finalPrice = engine.CalculatePrice(workOrder.Price, workOrder);
        workOrder.Price = finalPrice;

        Console.WriteLine();
        Console.WriteLine("Final WorkOrder:");
        Console.WriteLine(workOrder);
        Console.WriteLine("Schedule for date:");
        var list = schedule[workOrder.ScheduledDate];
        foreach (var w in list) Console.WriteLine($" * {w.Request.Description} assigned to {w.AssignedUsta.Name} - Price: {w.Price:C}");
    }

    static Usta ChooseLeastLoadedUsta(Usta[] ustalar, string specialty)
    {
        Usta best = null;
        foreach (var u in ustalar)
        {
            if (!string.Equals(u.Specialty, specialty, StringComparison.OrdinalIgnoreCase)) continue;
            if (best == null || u.CurrentLoad < best.CurrentLoad) best = u;
        }
        return best;
    }
}
