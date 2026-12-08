using Core.Domain;

namespace Core;

public static class SampleData
{
    public static IReadOnlyList<Product> Products() =>
    [
        Product.Create("p-01", "SKU-101", "Книга «C# у прикладах»", "шт", 45),
        Product.Create("p-02", "SKU-102", "Зошит А4 96 арк.", "шт", 120),
        Product.Create("p-03", "SKU-103", "Папір офісний A4", "упак", 35),
        Product.Create("p-04", "SKU-104", "Тонер-картридж", "шт", 6),
        Product.Create("p-05", "SKU-105", "Папір архівний", "кг", 80),
        Product.Create("p-06", "SKU-106", "Клей канцелярський", "л", 24),
        Product.Create("p-07", "SKU-107", "Олівець графітний HB", "шт", 85),
        Product.Create("p-08", "SKU-108", "Картон палітурний", "кг", 64),
        Product.Create("p-09", "SKU-109", "Чорнило для принтера", "л", 18),
        Product.Create("p-10", "SKU-110", "Степлер металевий", "шт", 3),
        Product.Create("p-11", "SKU-111", "Плівка для ламінування", "упак", 28),
        Product.Create("p-12", "SKU-112", "Маркер перманентний", "шт", 52),
        Product.Create("p-13", "SKU-113", "Клей ПВА палітурний", "кг", 43),
        Product.Create("p-14", "SKU-114", "Засіб для чищення", "л", 15),
        Product.Create("p-15", "SKU-115", "Блокнот тверда палітурка", "шт", 31),
        Product.Create("p-16", "SKU-116", "Файли прозорі A4", "упак", 40),
        Product.Create("p-17", "SKU-117", "Скоби для степлера №10", "упак", 8)
    ];
}