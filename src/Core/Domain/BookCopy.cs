namespace Core.Domain;

public sealed class Product
{
    private Product(string id, string sku, string name, string unit, int quantity)
    {
        if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Id не може бути порожнім.", nameof(id));
        if (string.IsNullOrWhiteSpace(sku)) throw new ArgumentException("SKU не може бути порожнім.", nameof(sku));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Назва не може бути порожньою.", nameof(name));
        if (string.IsNullOrWhiteSpace(unit)) throw new ArgumentException("Одиниця виміру не може бути порожньою.", nameof(unit));
        if (quantity < 0) throw new ArgumentOutOfRangeException(nameof(quantity), "Кількість не може бути від'ємною.");

        Id = id.Trim();
        Sku = sku.Trim().ToUpperInvariant();
        Name = name.Trim();
        Unit = unit.Trim();
        Quantity = quantity;
    }

    public string Id { get; }
    public string Sku { get; }
    public string Name { get; }
    public string Unit { get; }
    public int Quantity { get; private set; }

    public static Product Create(string id, string sku, string name, string unit, int quantity) =>
        new(id, sku, name, unit, quantity);

    public void ChangeQuantity(int newQuantity)
    {
        if (newQuantity < 0) throw new ArgumentOutOfRangeException(nameof(newQuantity), "Кількість не може бути від'ємною.");
        Quantity = newQuantity;
    }
}