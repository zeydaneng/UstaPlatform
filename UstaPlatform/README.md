# 🧰 UstaPlatform - Şehrin Uzmanlık Platformu

## Proje Özeti
UstaPlatform, vatandaşların (Citizen) uzmanlara (Usta) kolayca ulaşmasını sağlayan, dinamik fiyatlandırma (Plugin tabanlı) destekleyen bir konsol uygulamasıdır.

## Teknoloji
- C# (.NET 8.0)
- Visual Studio / dotnet CLI

## Proje Yapısı


UstaPlatform/
├── UstaPlatform.Domain
├── UstaPlatform.Pricing
├── UstaPlatform.Infrastructure
├── UstaPlatform.App
└── Plugins/


## Çalıştırma (Build & Run)
1. `dotnet build`
2. `dotnet run --project UstaPlatform.App`
3. veya Visual Studio'da `UstaPlatform.App`'i Startup Project yapıp ▶️ tuşuna basın.

## Plugins Klasörü
- DLL'leri (ör. `WeekendSurchargeRule.dll`) şu klasöre koyun:
  `UstaPlatform.App\bin\Debug\net8.0\Plugins\`
- Uygulamayı tekrar çalıştırın; yeni kurallar otomatik olarak yüklenecektir.

## Demo Çıktısı (Örnek)


=== UstaPlatform Demo ===
Selected Usta: Ali (Plumbing)
Loading plugins from: ...\Plugins
Loaded rules:

Weekend Surcharge +10%
Final WorkOrder: Fix leaking pipe assigned to Ali - Price: ₺220,00


## SOLID Uygulamaları
- **SRP:** Domain sınıfları tek sorumlulukta (Usta, Request, WorkOrder).
- **OCP:** Yeni fiyat kuralları DLL ile eklenir (IPricingRule).
- **DIP:** Üst katmanlar arayüzlere bağımlı (IPricingRule, IWorkOrderRepository).
- **ISP & LSP:** Küçük arayüzler ve substitutable implementasyonlar.

## Yeni Kural Ekleme (Özet)
1. Yeni Class Library oluşturun.
2. `IPricingRule`'ü implement edin.
3. Derleyip `.dll`'i `Plugins` klasörüne kopyalayın.
4. Uygulamayı çalıştırın.

## Yazar
cuma alzedan** — Bilgisayar Mühendisliği 