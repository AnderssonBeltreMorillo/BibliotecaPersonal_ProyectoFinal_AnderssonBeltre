# 📚 Proyecto Final — Biblioteca Personal (.NET MAUI)

Aplicación móvil multiplataforma desarrollada en **.NET MAUI (.NET 9.0)** para gestionar una biblioteca personal con persistencia local en **SQLite**, búsqueda externa de libros mediante **API REST**, navegación con **Shell FlyoutMenu**, temas adaptativos **Light/Dark** y estadísticas renderizadas con **GraphicsView**.

---

## ✨ Funcionalidades Implementadas

* **Base de Datos SQLite (`sqlite-net-pcl` + `SQLitePCLRaw.bundle_green`):**
  * Modelo `Book` con 12 propiedades (`Id`, `Title`, `Author`, `ISBN`, `Year`, `Genre`, `Pages`, `CoverUrl`, `IsRead`, `Rating`, `Notes`, `DateAdded`).
  * `DatabaseService` asíncrono con CRUD completo, filtros por estado/género, cálculo de estadísticas y carga automática de **12 libros de prueba**.
* **Consumo de API (`BookApiService`):**
  * Búsqueda por título, autor o ISBN en **Google Books API** (con respaldo automático en Open Library API ante límite HTTP 429).
  * Vista de detalle del libro encontrado y guardado directo en la biblioteca local SQLite.
* **Navegación Multi-página (`AppShell`):**
  * 5 vistas: `LibraryPage`, `BookDetailPage`, `AddBookPage`, `SearchPage` y `StatisticsPage`.
  * `FlyoutMenu` lateral y navegación con parámetros (`QueryProperty`).
* **Arquitectura MVVM Completa:**
  * 5 ViewModels (`LibraryViewModel`, `BookDetailViewModel`, `AddBookViewModel`, `SearchViewModel`, `StatisticsViewModel`) con `INotifyPropertyChanged`, `RelayCommand` y operaciones `async/await`.
  * Validación de formularios, búsqueda local en tiempo real, filtros, indicadores de carga, `EmptyView` y confirmación antes de eliminar.
* **Estilos y Temas Light/Dark (`App.xaml`):**
  * `ResourceDictionary` con paleta adaptativa mediante `AppThemeBinding` y 9 estilos globales reutilizables.
* **Estadísticas Visuales (`GraphicsView`):**
  * `StatisticsDrawable` (`IDrawable`) con tarjetas numéricas, gráfico circular (leídos vs. pendientes) y gráfico de barras por género con actualización dinámica.

---

## 📸 Capturas de Pantalla

### Temas Adaptativos (Light / Dark)

| Modo Claro (Light Mode) | Modo Oscuro (Dark Mode) |
| :---: | :---: |
| <img src="Capturas/Biblioteca_Light.png" alt="Biblioteca en Modo Claro" width="280"/> | <img src="Capturas/Biblioteca_Dark.png" alt="Biblioteca en Modo Oscuro" width="280"/> |

### Detalle, Búsqueda API y Estadísticas

| Detalle y Edición | Búsqueda en API | Estadísticas (`GraphicsView`) |
| :---: | :---: | :---: |
| <img src="Capturas/Detalle_Libro.png" alt="Detalle y edición de libro" width="240"/> | <img src="Capturas/Busqueda_API.png" alt="Resultados de búsqueda API" width="240"/> | <img src="Capturas/Estadisticas_GraphicsView.png" alt="Gráficos de estadísticas" width="240"/> |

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

## 🚀 Instrucciones de Ejecución

### Requisitos
* **Visual Studio 2022** con la carga de trabajo **.NET Multi-platform App UI (.NET MAUI)**.
* **.NET 9.0 SDK**.
* Emulador Android (**Pixel 5 - API 33**) o dispositivo físico Android con conexión a internet (para búsqueda en API y portadas).

### Pasos
1. Clonar el repositorio:
   ```bash
   git clone [https://github.com/AnderssonBeltreMorillo/BibliotecaPersonal_ProyectoFinal_AnderssonBeltre.git](https://github.com/AnderssonBeltreMorillo/BibliotecaPersonal_ProyectoFinal_AnderssonBeltre.git)
   cd BibliotecaPersonal_ProyectoFinal_AnderssonBeltre
   ```
2. Abrir `ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.sln` en **Visual Studio 2022**.
3. Restaurar paquetes NuGet (`sqlite-net-pcl`, `SQLitePCLRaw.bundle_green`) y compilar (`Ctrl + Shift + B`).
4. Seleccionar el emulador **Pixel 5 - API 33** y ejecutar con **`F5`**.

---

## 👨‍💻 Autor

**Andersson Hipólito Beltre Morillo** — Matrícula `2021-0853`  
Instituto Tecnológico de Las Américas (ITLA) • Introducción al Desarrollo de Aplicaciones Móviles • Profesor: Michael Grullon