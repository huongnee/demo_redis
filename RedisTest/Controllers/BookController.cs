using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout.Element;
using iText.Layout.Properties;
using Microsoft.AspNetCore.Mvc;
using RedisTest.Models;
using RedisTest.Repositories;
using StackExchange.Redis;
using System.Text.Json;

namespace RedisTest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : ControllerBase
    {
        private readonly string _oracleConn;
        private readonly IDatabase? _redisDb;

        public BookController(IConfiguration config)
        {
            _oracleConn = config.GetConnectionString("OracleConnection") ?? "";
            try 
            {
                var redis = ConnectionMultiplexer.Connect("localhost:6379");
                _redisDb = redis.GetDatabase();
            }
            catch
            {
                _redisDb = null; // Redis not available
            }
        }
        [HttpGet("pdf")]
        public IActionResult ExportBooksToPdf()
        {
            string cacheKey = "book_list";
            List<Book> books;

            // Lấy danh sách từ Redis hoặc Oracle
            if (_redisDb != null)
            {
                var cached = _redisDb.StringGet(cacheKey);
                if (!cached.IsNullOrEmpty)
                {
                    books = JsonSerializer.Deserialize<List<Book>>(cached) ?? new List<Book>();
                }
                else
                {
                    var repo = new BookRepository(_oracleConn);
                    books = repo.GetAllBooks();
                }
            }
            else
            {
                var repo = new BookRepository(_oracleConn);
                books = repo.GetAllBooks();
            }

            // Bắt đầu tạo file PDF bằng iText 7
            using var stream = new MemoryStream();
            var writer = new PdfWriter(stream);
            var pdf = new PdfDocument(writer);
            var document = new iText.Layout.Document(pdf);

            // Tạo font đậm
            var fontBold = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

            // Thêm tiêu đề
            document.Add(new Paragraph("DANH SÁCH SÁCH")
                .SetFont(fontBold)
                .SetFontSize(18)
                .SetTextAlignment(TextAlignment.CENTER));

            document.Add(new Paragraph("\n")); // Dòng trống

            // Tạo bảng 4 cột
            var table = new Table(4, true);
            table.AddHeaderCell(new Cell().Add(new Paragraph("Tên sách").SetFont(fontBold)));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Tác giả").SetFont(fontBold)));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Giá").SetFont(fontBold)));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Kho").SetFont(fontBold)));

            // Thêm dữ liệu
            foreach (var book in books)
            {
                table.AddCell(book.Name);
                table.AddCell(book.Author);
                table.AddCell(book.Price.ToString("N0"));
                table.AddCell(book.Stock > 0 ? "Còn" : "Hết");
            }

            document.Add(table);
            document.Close();

            return File(stream.ToArray(), "application/pdf", "books.pdf");
        }


        [HttpGet]
        public IActionResult GetBooks()
        {
            string cacheKey = "book_list";
            string message = "Lấy từ Oracle";

            // Try to get from Redis cache first
            if (_redisDb != null)
            {
                try
                {
                    var cached = _redisDb.StringGet(cacheKey);
                    if (!cached.IsNullOrEmpty)
                    {
                        var cachedBooks = JsonSerializer.Deserialize<List<Book>>(cached);
                        return Ok(new ApiResponse<List<Book>>
                        {
                            Success = true,
                            Message = "Lấy từ Redis cache",
                            Data = cachedBooks
                        });
                    }
                }
                catch
                {
                    // Redis error, continue without cache
                }
            }

            // Get from Oracle database
            try
            {
                var repo = new BookRepository(_oracleConn);
                var books = repo.GetAllBooks();

                // Try to cache in Redis if available
                if (_redisDb != null)
                {
                    try
                    {
                        _redisDb.StringSet(cacheKey, JsonSerializer.Serialize(books), TimeSpan.FromMinutes(30));
                        message = "Lấy từ Oracle và cache vào Redis";
                    }
                    catch
                    {
                        // Redis caching failed, but we still have data
                        message = "Lấy từ Oracle (Redis không khả dụng)";
                    }
                }
                else
                {
                    message = "Lấy từ Oracle (Redis không kết nối)";
                }

                return Ok(new ApiResponse<List<Book>>
                {
                    Success = true,
                    Message = message,
                    Data = books
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Lỗi kết nối database: {ex.Message}",
                    Data = null
                });
            }
        }
    }
}
