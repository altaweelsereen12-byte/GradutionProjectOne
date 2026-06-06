namespace GraduationProjectDomain.Dtos
{
    // ──────────────────────────────────────────────────────────────
    //  DTOs for Global Search
    //  Add these classes to your existing Dtos folder/file
    // ──────────────────────────────────────────────────────────────

    /// <summary>One result item — can be a product OR a service.</summary>
    public class GlobalSearchItemDto
    {
        public int Id { get; set; }

        /// <summary>"product" or "service"</summary>
        public string Type { get; set; } = null!;

        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? Category { get; set; }

        /// <summary>Used by Products (base64 string).</summary>
        public string? ImageBase64 { get; set; }

        /// <summary>Used by Services (URL string).</summary>
        public string? ImageUrl { get; set; }
    }

    /// <summary>Paginated wrapper returned by the search endpoint.</summary>
    public class GlobalSearchResultDto
    {
        public string Query { get; set; } = "";
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public List<GlobalSearchItemDto> Items { get; set; } = new();
    }
}