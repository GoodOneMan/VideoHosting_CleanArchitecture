VideoApp/
├── VideoApp.Domain/               # Слой domain-сущностей и интерфейсов
│   ├── Entities/
│   │   └── Video.cs
│   ├── Enums/
│   │   └── VideoStatus.cs
│   └── Exceptions/
│       └── DomainException.cs
├── VideoApp.Application/          # Слой бизнес-логики
│   ├── Common/
│   │   ├── Interfaces/
│   │   │   ├── IApplicationDbContext.cs
│   │   │   └── IFileStorage.cs
│   │   ├── Behaviours/
│   │   │   └── ValidationBehaviour.cs
│   │   └── Mappings/
│   │       └── MappingProfile.cs
│   ├── Videos/
│   │   ├── Commands/
│   │   │   ├── CreateVideoCommand.cs
│   │   │   ├── UpdateVideoCommand.cs
│   │   │   └── DeleteVideoCommand.cs
│   │   ├── Queries/
│   │   │   ├── GetVideoByIdQuery.cs
│   │   │   ├── GetVideosListQuery.cs
│   │   │   └── GetVideoStreamQuery.cs
│   │   └── Dtos/
│   │       └── VideoDto.cs
│   └── DependencyInjection.cs
├── VideoApp.Infrastructure/       # Слой инфраструктуры
│   ├── Persistence/
│   │   ├── ApplicationDbContext.cs
│   │   ├── Configurations/
│   │   │   └── VideoConfiguration.cs
│   │   └── Repositories/
│   │       └── VideoRepository.cs
│   ├── FileStorage/
│   │   └── LocalFileStorage.cs
│   └── DependencyInjection.cs
└── VideoApp.Web/                  # Презентационный слой (Blazor Server)
    ├── Pages/
    │   ├── Videos/
    │   │   ├── Index.razor          # список видео
    │   │   ├── Create.razor         # добавление видео
    │   │   ├── Edit.razor           # редактирование метаданных
    │   │   └── Watch.razor          # просмотр видео с плеером
    │   └── _Layout.cshtml
    ├── Controllers/
    │   └── VideoStreamController.cs # отдача видеофайлов с поддержкой Range
    ├── Program.cs
    ├── appsettings.json
    └── VideoApp.Web.csproj