using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TimesheetManagement.Application.DTOs
{
    public class PaginationResponseDto<T>
    {
        [JsonPropertyName("items")]
        public IEnumerable<T>? Items { get; set; }
        
        [JsonPropertyName("totalItems")]
        public int TotalItems { get; set; }
        
        [JsonPropertyName("totalPages")]
        public int TotalPages { get; set; }
        
        [JsonPropertyName("pageNumber")]
        public int PageNumber { get; set; }
        
        [JsonPropertyName("pageSize")]
        public int PageSize { get; set; }
    }

    public class StatusGroupedPaginationResponse<T>
    {
        public string Status { get; set; } = string.Empty;
        public PaginationResponseDto<T> Data { get; set; } = new();
    }
}
