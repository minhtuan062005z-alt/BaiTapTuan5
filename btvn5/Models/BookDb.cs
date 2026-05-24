using System.Globalization;

namespace btvn5.Models;

public static class BookDb
{
    public static readonly IReadOnlyList<Category> Categories = new List<Category>
    {
        new() { CategoryId = 1, CategoryName = "Cuộc sống" },
        new() { CategoryId = 2, CategoryName = "Lập trình" },
        new() { CategoryId = 3, CategoryName = "Sức khỏe" },
        new() { CategoryId = 4, CategoryName = "Kinh doanh" },
    };

    public static readonly IReadOnlyList<Book> Books = new List<Book>
    {
        new()
        {
            Id = 1,
            Title = "Cuộc Sống Nhẹ Tênh",
            Author = "Nguyễn An",
            Price = 61000m,
            CategoryId = 1,
            Image = "/images/covers/cover-1.png",
            Description = "Một cuốn sách nhỏ giúp bạn sắp xếp lại nhịp sống: bớt vội vàng, nhiều bình an, và biết yêu những điều giản dị."
        },
        new()
        {
            Id = 2,
            Title = "Rất Giống Cuộc Đời",
            Author = "Hà Dĩ",
            Price = 110000m,
            CategoryId = 1,
            Image = "/images/covers/cover-2.png",
            Description = "Những câu chuyện ngắn, ấm và thật. Đọc chậm, để thấy mình trong đó."
        },
        new()
        {
            Id = 3,
            Title = "Java Căn Bản Đến Nâng Cao",
            Author = "Trần Minh",
            Price = 189000m,
            CategoryId = 2,
            Image = "/images/covers/cover-3.png",
            Description = "Học Java theo lộ trình rõ ràng: OOP, Collections, Stream, và best practices để làm dự án thực tế."
        },
        new()
        {
            Id = 4,
            Title = "Web Design Tối Giản",
            Author = "Lê Phương",
            Price = 149000m,
            CategoryId = 2,
            Image = "/images/covers/cover-4.png",
            Description = "Nguyên tắc bố cục, màu sắc, typography và UI components để dựng layout đẹp, dễ đọc và thân thiện."
        },
        new()
        {
            Id = 5,
            Title = "Ăn Ngủ Khoa Học",
            Author = "Bác sĩ Nam",
            Price = 99000m,
            CategoryId = 3,
            Image = "/images/covers/cover-5.png",
            Description = "Tối ưu thói quen ăn uống và giấc ngủ: đơn giản, thực hành được, dựa trên kiến thức khoa học phổ thông."
        },
        new()
        {
            Id = 6,
            Title = "Kỷ Luật Tài Chính Cá Nhân",
            Author = "Phạm Linh",
            Price = 125000m,
            CategoryId = 4,
            Image = "/images/covers/cover-6.png",
            Description = "Từ quản lý chi tiêu đến lập quỹ dự phòng và đầu tư cơ bản. Một hệ thống dễ áp dụng cho người mới."
        },
    };

    public static string FormatVnd(decimal value)
    {
        var culture = new CultureInfo("vi-VN");
        return string.Format(culture, "{0:N0} VND", value);
    }
}

