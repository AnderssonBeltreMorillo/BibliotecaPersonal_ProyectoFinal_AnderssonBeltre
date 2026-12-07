<div align="center">

# 📚 Proyecto Final — Biblioteca Personal (.NET MAUI)

**Gestión integral de colección de libros: SQLite CRUD + Google Books API + Shell FlyoutMenu + Light/Dark Themes + Estadísticas en `GraphicsView`**

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![.NET MAUI](https://img.shields.io/badge/.NET%20MAUI-Multiplatform-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://learn.microsoft.com/dotnet/maui/)
[![SQLite](https://img.shields.io/badge/SQLite-sqlite--net--pcl-003B57?style=for-the-badge&logo=sqlite&logoColor=white)](https://github.com/praeclarum/sqlite-net)
[![Google Books API](https://img.shields.io/badge/API-Google%20Books%20%2B%20OpenLibrary-4285F4?style=for-the-badge&logo=google&logoColor=white)](https://developers.google.com/books)
[![Android](https://img.shields.io/badge/Android-API%2033-3DDC84?style=for-the-badge&logo=android&logoColor=black)](https://developer.android.com/)
[![ITLA](https://img.shields.io/badge/ITLA-Desarrollo%20de%20Software-0A2E6E?style=for-the-badge)](https://itla.edu.do/)

[Capturas](#-capturas-de-pantalla) • [Arquitectura](#-arquitectura-mvvm) • [Flujo API](#-flujo-de-búsqueda-api-y-persistencia) • [Navegación](#-mapa-de-navegación-shell) • [Componentes](#-componentes-implementados) • [Estructura](#-estructura-del-proyecto) • [Ejecución](#-instalación-y-ejecución)

</div>

---

## 📋 Descripción

Aplicación móvil multiplataforma desarrollada en **.NET MAUI (.NET 9.0)** como **Proyecto Final** de **Introducción al Desarrollo de Aplicaciones Móviles (ITLA)**.

Integra las 16 competencias del curso en una sola solución:
* **Base de Datos SQLite:** Modelo `Book` (12 propiedades), `DatabaseService` asíncrono con CRUD completo, filtros por estado/género, estadísticas y precarga automática de **12 libros de prueba**.
* **Consumo de API REST:** Búsqueda por título, autor o ISBN en **Google Books API**, respaldo automático con **Open Library API** ante límite `HTTP 429`, vista de detalle y guardado directo en SQLite.
* **Navegación Multi-página:** `AppShell` con `FlyoutMenu`, 5 páginas independientes y paso de parámetros con `QueryProperty`.
* **Arquitectura MVVM:** 5 ViewModels con `INotifyPropertyChanged`, `RelayCommand`, validaciones, búsqueda local, `EmptyView` y confirmación antes de eliminar.
* **Temas y Gráficos:** `ResourceDictionary` con 9 estilos globales adaptativos (`AppThemeBinding` Light/Dark) y `GraphicsView` (`StatisticsDrawable`) con gráfico circular, barras por género y contadores dinámicos.

---

## 📸 Capturas de Pantalla

### Temas Adaptativos (Light / Dark)

| Modo Claro (Light Mode) | Modo Oscuro (Dark Mode) |
| :---: | :---: |
| <img src="Capturas/Biblioteca_Light.png" alt="Biblioteca en Modo Claro" width="280"/> | <img src="Capturas/Biblioteca_Dark.png" alt="Biblioteca en Modo Oscuro" width="280"/> |

### Detalle, Búsqueda API y Estadísticas

| Detalle y Edición (`BookDetailPage`) | Búsqueda en API (`SearchPage`) | Estadísticas (`GraphicsView`) |
| :---: | :---: | :---: |
| <img src="Capturas/Detalle_Libro.png" alt="Detalle y edición de libro" width="240"/> | <img src="Capturas/Busqueda_API.png" alt="Resultados de búsqueda API" width="240"/> | <img src="Capturas/Estadisticas_GraphicsView.png" alt="Gráficos de estadísticas" width="240"/> |

---

## 🧭 Arquitectura MVVM

```mermaid
flowchart TD
    APP["App.xaml<br/>ResourceDictionary + AppThemeBinding + Converters"] --> SHELL["AppShell.xaml / .cs<br/>FlyoutMenu + Rutas"]
    SHELL --> VIEWS["Views (5 Páginas XAML)<br/>Library | Detail | Add | Search | Statistics"]
    VIEWS <-->|"DataBinding + RelayCommand"| VMS["ViewModels (5 Clases)<br/>INotifyPropertyChanged + Async/Await"]
    VMS <-->|"CRUD / Filtros / Stats"| DB["DatabaseService.cs<br/>SQLiteAsyncConnection"]
    DB --> SQLITE[("SQLite Local<br/>biblioteca_personal.db3")]
    VMS <-->|"HttpClient JSON"| API["BookApiService.cs<br/>Google Books + Open Library Fallback"]
    VMS -->|"StatsUpdated + Invalidate()"| DRAW["StatisticsDrawable.cs<br/>IDrawable (Pie + Barras + Totales)"]
    DB --> MODELS["Models<br/>Book | BookSearchResult | BookDetail"]
    API --> MODELS
```

---

## ⚡ Flujo de Búsqueda API y Persistencia

```mermaid
sequenceDiagram
    actor Usuario
    participant UI as SearchPage
    participant VM as SearchViewModel
    participant API as BookApiService
    participant GB as Google Books API
    participant OL as Open Library API
    participant DB as DatabaseService (SQLite)

    Usuario->>UI: Escribe título/autor y pulsa Buscar
    UI->>VM: SearchCommand -> SearchAsync()
    VM->>API: SearchBooksAsync(query)
    API->>GB: GET /books/v1/volumes?q=...
    alt Respuesta 200 OK
        GB-->>API: JSON de volúmenes
    else HTTP 429 Too Many Requests / Error
        API->>OL: GET /search.json?q=...
        OL-->>API: JSON de respaldo (con portadas y metadatos)
    end
    API-->>VM: List<BookSearchResult>
    VM-->>UI: Actualiza CollectionView
    Usuario->>UI: Selecciona libro y pulsa "Agregar a Mi Biblioteca"
    VM->>API: GetBookDetailAsync(id)
    API-->>VM: BookDetail completo
    VM->>DB: SaveBookAsync(book)
    DB-->>VM: Registro guardado en tabla 'books'
    VM-->>UI: Alerta de confirmación
```

---

## 🗺️ Mapa de Navegación Shell

```mermaid
flowchart LR
    MENU["☰ FlyoutMenu<br/>(AppShell)"] --> LIB["📚 LibraryPage<br/>Route: library"]
    MENU --> SRC["🔍 SearchPage<br/>Route: search"]
    MENU --> STA["📊 StatisticsPage<br/>Route: statistics"]

    LIB -->|"GoToAsync('addbook')"| ADD["➕ AddBookPage<br/>Registro manual"]
    LIB -->|"GoToAsync('bookdetail?bookId=ID')"| DET["✏️ BookDetailPage<br/>QueryProperty: BookId"]
    ADD -->|"GoToAsync('..')"| LIB
    DET -->|"Guardar / Eliminar / Cancelar"| LIB
```

---

## 🧩 Componentes Implementados

| Capa / Archivo | Tecnología / Patrón | Responsabilidad |
| :--- | :--- | :--- |
| **`Models/Book.cs`** | `SQLite` (`[Table("books")]`) | Entidad principal con 12 propiedades (`Id`, `Title`, `Author`, `ISBN`, `Year`, `Genre`, `Pages`, `CoverUrl`, `IsRead`, `Rating`, `Notes`, `DateAdded`). |
| **`Models/BookSearchResult.cs` y `BookDetail.cs`** | DTOs REST | Modelos de respuesta para resultados de búsqueda y detalle completo de la API. |
| **`Services/DatabaseService.cs`** | `SQLiteAsyncConnection` (`InitAsync`) | 9+ métodos CRUD/filtros/estadísticas sin bloquear el hilo UI y precarga de 12 libros iniciales. |
| **`Services/BookApiService.cs`** | `HttpClient` + `System.Text.Json` | Consumo de Google Books API con fallback automático a Open Library API y conversión de portadas a HTTPS. |
| **`ViewModels/*.cs` (5 archivos)** | `MVVM` (`INotifyPropertyChanged`, `RelayCommand`) | Gestión de estado, filtros, búsqueda local, validaciones, manejo de errores (`try-catch`) y comandos asíncronos. |
| **`Drawables/StatisticsDrawable.cs`** | `IDrawable` / `ICanvas` | Renderizado en `GraphicsView`: 4 tarjetas numéricas, gráfico circular (leídos vs. pendientes) y barras por género. |
| **`Converters/*.cs` (4 archivos)** | `IValueConverter` | Formateo de estado leído, color de estado, estrellas de calificación (`★☆`) e inversión booleana. |
| **`App.xaml`** | `ResourceDictionary` + `AppThemeBinding` | Paleta Light/Dark de biblioteca y 9 estilos globales reutilizables. |
| **`AppShell.xaml(.cs)`** | `.NET MAUI Shell` | `FlyoutMenu` principal y registro de rutas secundarias con parámetros. |

---

## 📁 Estructura del Proyecto

```text
ProyectoFinal_BibliotecaPersonal_AnderssonBeltre/
├── Capturas/
│   ├── Biblioteca_Light.png
│   ├── Biblioteca_Dark.png
│   ├── Detalle_Libro.png
│   ├── Busqueda_API.png
│   └── Estadisticas_GraphicsView.png
├── Converters/
│   ├── BoolToReadConverter.cs
│   ├── BoolToReadColorConverter.cs
│   ├── InverseBoolConverter.cs
│   └── RatingToStarsConverter.cs
├── Drawables/
│   └── StatisticsDrawable.cs
├── Helpers/
│   └── RelayCommand.cs
├── Models/
│   ├── Book.cs
│   ├── BookDetail.cs
│   └── BookSearchResult.cs
├── Services/
│   ├── BookApiService.cs
│   └── DatabaseService.cs
├── ViewModels/
│   ├── AddBookViewModel.cs
│   ├── BookDetailViewModel.cs
│   ├── LibraryViewModel.cs
│   ├── SearchViewModel.cs
│   └── StatisticsViewModel.cs
├── Views/
│   ├── AddBookPage.xaml(.cs)
│   ├── BookDetailPage.xaml(.cs)
│   ├── LibraryPage.xaml(.cs)
│   ├── SearchPage.xaml(.cs)
│   └── StatisticsPage.xaml(.cs)
├── App.xaml(.cs)
├── AppShell.xaml(.cs)
└── MauiProgram.cs
```

---

## 🚀 Instalación y Ejecución

### Requisitos
* **Visual Studio 2022** con la carga de trabajo **.NET Multi-platform App UI (.NET MAUI)**.
* **.NET 9.0 SDK**.
* Paquetes NuGet:
  * `sqlite-net-pcl`
  * `SQLitePCLRaw.bundle_green`
* Emulador Android (**Pixel 5 — Android 13.0 / API 33**) o dispositivo físico con conexión a internet.

### Pasos
1. Clonar el repositorio:
   ```bash
   git clone [https://github.com/AnderssonBeltreMorillo/BibliotecaPersonal_ProyectoFinal_AnderssonBeltre.git](https://github.com/AnderssonBeltreMorillo/BibliotecaPersonal_ProyectoFinal_AnderssonBeltre.git)
   cd BibliotecaPersonal_ProyectoFinal_AnderssonBeltre
   ```
2. Abrir `ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.sln` en **Visual Studio 2022**.
3. Restaurar paquetes NuGet y compilar (**`Ctrl + Shift + B`**).
4. Seleccionar **Pixel 5 - API 33** y ejecutar con **`F5`**.

---

## 👨‍💻 Autor

**Andersson Hipólito Beltre Morillo** — Matrícula `2021-0853`  
*Instituto Tecnológico de Las Américas (ITLA) • Profesor: Michael Grullon*

[![GitHub](https://img.shields.io/badge/GitHub-AnderssonBeltreMorillo-181717?style=flat-square&logo=github)](https://github.com/AnderssonBeltreMorillo)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-Andersson%20Beltre-0A66C2?style=flat-square&logo=linkedin)](https://www.linkedin.com/in/andersson-hipolito-beltre-morillo-b55212285)