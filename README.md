# CalendarApp

Lekfullt Windows-program där en liten figur berättar **dagens datum och aktuell vecka i Sverige** (ISO 8601: måndag–söndag,
vecka 1 = veckan med årets första torsdag), beräknat i svensk tid (Europe/Stockholm).

## Struktur

```
Calendar.sln
├── src/
│   ├── Calendar.Core/        Logik (inget UI) – veckoberäkning, tidszon, svenska texter
│   └── Calendar.App/         WPF-programmet (CalendarApp.exe): figur, pratbubbla, veckoremsa
├── tests/
│   └── Calendar.Core.Tests/  xUnit-tester
├── installer/
│   └── Calendar.Installer/   WiX-projekt som bygger CalendarApp.msi
├── build.ps1                 Bygg/test/paketera – samma skript lokalt och i CI
└── .github/workflows/ci.yml  CI-pipeline (GitHub Actions)
```

## Kom igång

Kräver .NET 9 SDK.

```powershell
dotnet run --project src/Calendar.App      # kör appen
./build.ps1                                # bygg + test
./build.ps1 -Target Package                # bygg + test + artifacts/installer/CalendarApp.msi
```

## Installera (för kollegor)

Dubbelklicka på `CalendarApp.msi`. Programmet installeras i `C:\Program Files\CalendarApp`
och får en genväg i Startmenyn. Ingen .NET-installation behövs (self-contained).
Avinstallera via *Inställningar → Appar*.

## CI (GitHub Actions)

[`.github/workflows/ci.yml`](.github/workflows/ci.yml) kör bygg + tester på en Windows-maskin
hos GitHub vid varje push och pull request. Resultatet syns under fliken **Actions** och
som en grön/röd markering på commits och pull requests.

På `main` byggs även `CalendarApp.msi`. Ladda ner den från körningen under
*Actions → (välj körning) → Artifacts*.

Ingen egen server behövs.
