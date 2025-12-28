namespace ProductManagementSystem.DTOs
{
    public class PartyDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Email { get; set; }
        public string? Phone { get; set; }
    }

    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal CurrentRate { get; set; }
    }

    public class ProductRateUpdateDto
    {
        public int ProductId { get; set; }
        public decimal NewRate { get; set; }
    }

    public class AssignProductDto
    {
        public int PartyId { get; set; }
        public int ProductId { get; set; }
    }

    public class CreateInvoiceDto
    {
        public int PartyId { get; set; }
        public List<InvoiceItemDto> Items { get; set; } = new();
    }

    public class InvoiceItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    // Result class for the Stored Procedure
    public class InvoiceSearchResult
    {
        public int InvoiceId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string PartyName { get; set; } = null!;
    }
}