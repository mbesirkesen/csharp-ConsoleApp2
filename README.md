# ConsoleApp2

Basit bir C# konsol uygulaması: `Insan` modeli ile kişi bilgilerini oluşturup konsola yazdırır.

## Gereksinimler

- [.NET Framework 4.6.1](https://dotnet.microsoft.com/download/dotnet-framework) veya üzeri
- Windows: [Visual Studio 2022](https://visualstudio.microsoft.com/) (veya Build Tools ile MSBuild)

## Projeyi çalıştırma

### Visual Studio

1. `ConsoleApp2.sln` dosyasını açın.
2. **Debug** → **Start Debugging** (F5).

### Komut satırı (Windows)

```powershell
msbuild ConsoleApp2.sln /p:Configuration=Release
.\ConsoleApp2\bin\Release\ConsoleApp2.exe
```

## Proje yapısı

```
ConsoleApp2/
├── Insan.cs      # Kişi modeli
├── Program.cs    # Giriş noktası
└── App.config    # Uygulama yapılandırması
```
