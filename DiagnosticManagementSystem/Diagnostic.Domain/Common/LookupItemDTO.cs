using System.ComponentModel.DataAnnotations;

namespace Diagnostic.Domain.Common
{
    public class LookupItemDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class FrequencyOptionDTO
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
    }
}
