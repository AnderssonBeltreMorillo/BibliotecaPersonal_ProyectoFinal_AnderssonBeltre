using ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Models;
using SQLite;

namespace ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Services;

public class LibraryStatistics
{
    public int TotalBooks { get; set; }
    public int ReadBooks { get; set; }
    public int UnreadBooks { get; set; }
    public int TotalPagesRead { get; set; }
    public Dictionary<string, int> BooksByGenre { get; set; } = new();
}

public class DatabaseService
{
    private SQLiteAsyncConnection? _database;

    private async Task InitAsync()
    {
        if (_database is not null)
            return;

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "biblioteca_personal.db3");
        _database = new SQLiteAsyncConnection(dbPath);
        await _database.CreateTableAsync<Book>();
    }

    public async Task<int> SaveBookAsync(Book book)
    {
        await InitAsync();
        if (book.Id != 0)
            return await _database!.UpdateAsync(book);

        if (book.DateAdded == default)
            book.DateAdded = DateTime.Now;

        return await _database!.InsertAsync(book);
    }

    public async Task<List<Book>> GetBooksAsync()
    {
        await InitAsync();
        return await _database!.Table<Book>()
            .OrderByDescending(b => b.DateAdded)
            .ToListAsync();
    }

    public async Task<Book?> GetBookByIdAsync(int id)
    {
        await InitAsync();
        return await _database!.Table<Book>()
            .Where(b => b.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<List<Book>> GetBooksByGenreAsync(string genre)
    {
        await InitAsync();
        return await _database!.Table<Book>()
            .Where(b => b.Genre == genre)
            .ToListAsync();
    }

    public async Task<List<Book>> GetReadBooksAsync()
    {
        await InitAsync();
        return await _database!.Table<Book>()
            .Where(b => b.IsRead)
            .ToListAsync();
    }

    public async Task<List<Book>> GetUnreadBooksAsync()
    {
        await InitAsync();
        return await _database!.Table<Book>()
            .Where(b => !b.IsRead)
            .ToListAsync();
    }

    public async Task<int> DeleteBookAsync(Book book)
    {
        await InitAsync();
        return await _database!.DeleteAsync(book);
    }

    public async Task<int> UpdateReadStatusAsync(int bookId, bool isRead)
    {
        await InitAsync();
        var book = await GetBookByIdAsync(bookId);
        if (book is null)
            return 0;

        book.IsRead = isRead;
        return await _database!.UpdateAsync(book);
    }

    public async Task<LibraryStatistics> GetStatisticsAsync()
    {
        await InitAsync();
        var books = await GetBooksAsync();

        var stats = new LibraryStatistics
        {
            TotalBooks = books.Count,
            ReadBooks = books.Count(b => b.IsRead),
            UnreadBooks = books.Count(b => !b.IsRead),
            TotalPagesRead = books.Where(b => b.IsRead).Sum(b => b.Pages),
            BooksByGenre = books
                .GroupBy(b => string.IsNullOrWhiteSpace(b.Genre) ? "General" : b.Genre)
                .ToDictionary(g => g.Key, g => g.Count())
        };

        return stats;
    }

    public async Task SeedDefaultBooksAsync()
    {
        await InitAsync();
        var count = await _database!.Table<Book>().CountAsync();
        if (count > 0)
            return;

        var defaultBooks = new List<Book>
        {
            new() { Title = "Clean Code", Author = "Robert C. Martin", ISBN = "9780132350884", Year = 2008, Genre = "Tecnología", Pages = 464, CoverUrl = "https://covers.openlibrary.org/b/isbn/9780132350884-M.jpg", IsRead = true, Rating = 5, Notes = "Referencia clave de buenas prácticas en programación.", DateAdded = DateTime.Now.AddDays(-12) },
            new() { Title = "The Pragmatic Programmer", Author = "Andrew Hunt & David Thomas", ISBN = "9780135957059", Year = 2019, Genre = "Tecnología", Pages = 352, CoverUrl = "https://covers.openlibrary.org/b/isbn/9780135957059-M.jpg", IsRead = true, Rating = 5, Notes = "Enfoque práctico de arquitectura y carrera técnica.", DateAdded = DateTime.Now.AddDays(-11) },
            new() { Title = "Designing Data-Intensive Applications", Author = "Martin Kleppmann", ISBN = "9781449373320", Year = 2017, Genre = "Tecnología", Pages = 616, CoverUrl = "https://covers.openlibrary.org/b/isbn/9781449373320-M.jpg", IsRead = false, Rating = 5, Notes = "Pendiente para profundizar en sistemas distribuidos.", DateAdded = DateTime.Now.AddDays(-10) },
            new() { Title = "Atomic Habits", Author = "James Clear", ISBN = "9780735211292", Year = 2018, Genre = "Desarrollo Personal", Pages = 320, CoverUrl = "https://covers.openlibrary.org/b/isbn/9780735211292-M.jpg", IsRead = true, Rating = 5, Notes = "Sistemas diarios y mejora del 1%.", DateAdded = DateTime.Now.AddDays(-9) },
            new() { Title = "Deep Work", Author = "Cal Newport", ISBN = "9781455586691", Year = 2016, Genre = "Desarrollo Personal", Pages = 296, CoverUrl = "https://covers.openlibrary.org/b/isbn/9781455586691-M.jpg", IsRead = true, Rating = 4, Notes = "Bloques de concentración sin distracciones.", DateAdded = DateTime.Now.AddDays(-8) },
            new() { Title = "Cien Años de Soledad", Author = "Gabriel García Márquez", ISBN = "9780307474728", Year = 1967, Genre = "Ficción", Pages = 417, CoverUrl = "https://covers.openlibrary.org/b/isbn/9780307474728-M.jpg", IsRead = true, Rating = 5, Notes = "Clásico latinoamericano.", DateAdded = DateTime.Now.AddDays(-7) },
            new() { Title = "1984", Author = "George Orwell", ISBN = "9780451524935", Year = 1949, Genre = "Ficción", Pages = 328, CoverUrl = "https://covers.openlibrary.org/b/isbn/9780451524935-M.jpg", IsRead = true, Rating = 5, Notes = "Distopía política y vigilancia.", DateAdded = DateTime.Now.AddDays(-6) },
            new() { Title = "Dune", Author = "Frank Herbert", ISBN = "9780441172719", Year = 1965, Genre = "Ciencia Ficción", Pages = 688, CoverUrl = "https://covers.openlibrary.org/b/isbn/9780441172719-M.jpg", IsRead = false, Rating = 4, Notes = "Arrakis y política espacial.", DateAdded = DateTime.Now.AddDays(-5) },
            new() { Title = "Project Hail Mary", Author = "Andy Weir", ISBN = "9780593135204", Year = 2021, Genre = "Ciencia Ficción", Pages = 496, CoverUrl = "https://covers.openlibrary.org/b/isbn/9780593135204-M.jpg", IsRead = true, Rating = 5, Notes = "Ciencia aplicada y supervivencia.", DateAdded = DateTime.Now.AddDays(-4) },
            new() { Title = "El Hobbit", Author = "J.R.R. Tolkien", ISBN = "9780547928227", Year = 1937, Genre = "Fantasía", Pages = 310, CoverUrl = "https://covers.openlibrary.org/b/isbn/9780547928227-M.jpg", IsRead = true, Rating = 5, Notes = "Aventura clásica de fantasía.", DateAdded = DateTime.Now.AddDays(-3) },
            new() { Title = "El Nombre del Viento", Author = "Patrick Rothfuss", ISBN = "9780756404741", Year = 2007, Genre = "Fantasía", Pages = 662, CoverUrl = "https://covers.openlibrary.org/b/isbn/9780756404741-M.jpg", IsRead = false, Rating = 4, Notes = "Crónica del Asesino de Reyes.", DateAdded = DateTime.Now.AddDays(-2) },
            new() { Title = "Sapiens", Author = "Yuval Noah Harari", ISBN = "9780062316097", Year = 2014, Genre = "Historia", Pages = 443, CoverUrl = "https://covers.openlibrary.org/b/isbn/9780062316097-M.jpg", IsRead = false, Rating = 4, Notes = "Historia breve de la humanidad.", DateAdded = DateTime.Now.AddDays(-1) }
        };

        await _database.InsertAllAsync(defaultBooks);
    }
}