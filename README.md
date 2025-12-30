# RepairDesk (WPF lõpp-projekt MVP)

See on **valmis projektiskelet** sinu lõpp-projekti nõuetele (DDD + SOLID + MVVM + EF Core 8 + pärilus + workflow + CSV eksport).

## Domeen
**Remonditellimuste haldus**:
- **Aggregate Root A:** `WorkOrder` (töö/ tellimus, staatuseloogika)
- **Aggregate Root B:** `Asset` (inventar; pärilus `LaptopAsset` / `VehicleAsset`)
- Lisadomeen: `Customer` (klient), `Technician` (tehnik)

## Nõuded – kus mis on
- **DDD kihid**
  - `RepairDesk.Domain` – entiteedid, agregaat, domeenireeglid (Guard/DomainException), workflow
  - `RepairDesk.Application` – use case teenused, DTO-d, repo abstraktsioonid, FluentValidation, CSV export
  - `RepairDesk.Infrastructure` – EF Core DbContext, konfiguratsioonid, seed, repository-d, logimine
  - `RepairDesk.UI` – WPF MVVM (CommunityToolkit), viisakad veateated, CSV salvestamine

- **Pärilus**: `Asset` -> `LaptopAsset` / `VehicleAsset` (EF **TPH** discriminator)
- **Unikaalsus**: `Asset.AssetTag` (unique index), `Customer.Email` (unique), `WorkOrder.Number` (unique)
- **Seosed**
  - 1-N: `Customer` -> `WorkOrder` (FK WorkOrders.CustomerId)
  - N-N: `WorkOrder` -> `Technician` läbi `WorkOrderAssignments` (owned collection + TechnicianId)
- **Workflow**: `WorkOrderStatus` + meetodid `Submit/Start/Complete/Cancel` (reeglid Domain kihis)
- **Eksport**: `CsvExporter.WorkOrderToCsv(...)` + UI nupp “Ekspordi CSV”
- **Jõudlus**: `AsNoTracking()` loetelute päringutes (Infrastructure repo)
- **Logimine**: Serilog -> LocalAppData\RepairDesk\logs\app-YYYYMMDD.log

## Käivitamine (Windows)
1. Installi **.NET 8 SDK** ja Visual Studio 2022 (või Rider).
2. Ava `RepairDesk.sln`.
3. Tee `RepairDesk.UI` projekt Startup Project.
4. **EF migratsioonid** (soovitus):
   - Kuna siin keskkonnas dotnet-CLI ei olnud, on migratsioonide kaust tühi.
   - Loo migratsioonid enda arvutis:
     ```powershell
     cd RepairDesk.Infrastructure
     dotnet tool install --global dotnet-ef
     dotnet add package Microsoft.EntityFrameworkCore.Tools --version 8.0.8
     dotnet ef migrations add InitialCreate --startup-project ..\RepairDesk.UI
     dotnet ef database update --startup-project ..\RepairDesk.UI
     ```
5. Käivita app. DB fail tekib automaatselt:
   - `%LOCALAPPDATA%\RepairDesk\repairdesk.db`

## MVP UI märkused
- Assets: korralik master-detail + derived tüübid vormis (Laptop/Vehicle).
- WorkOrders: master-detail + filtrid (text + status + kuupäevad). Itemide lisamine on MVP-s lihtsustatud (AssetId GUID käsitsi).
- Workflow: MVP-s staatuseloogika töötab WorkOrderId GUID alusel.

## Arhitektuuriskeem (Mermaid)
```mermaid
flowchart LR
  UI[RepairDesk.UI] --> APP[RepairDesk.Application]
  APP --> DOM[RepairDesk.Domain]
  APP --> INF[RepairDesk.Infrastructure]
  INF --> DB[(SQLite)]
  INF --> DOM
```

## Andmemudeli skeem (Mermaid)
```mermaid
erDiagram
  CUSTOMER ||--o{ WORKORDER : has
  WORKORDER ||--o{ WORKORDERITEM : contains
  ASSET ||--o{ WORKORDERITEM : referenced_by
  WORKORDER ||--o{ WORKORDERASSIGNMENT : assigns
  TECHNICIAN ||--o{ WORKORDERASSIGNMENT : assigned_to

  ASSET {
    Guid Id
    string AssetTag "unique"
    string DisplayName
    string Discriminator "TPH"
  }
```

## Mida sa saad kiirelt täiendada (et hinne oleks parem)
- WorkOrder detailis: assetide valik ComboBoxist (mitte GUID käsitsi)
- Technician CRUD (praegu ainult seed)
- Paging suurte listide jaoks
- Domain eventid (nt WorkOrderCompletedEvent) + logimine
- Parema UX jaoks: eraldi Add/Edit dialogid
