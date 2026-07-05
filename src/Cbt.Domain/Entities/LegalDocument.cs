namespace Cbt.Domain.Entities;

public class LegalDocument
{
    public Guid Id { get; set; }
    public Enums.DocumentType DocumentType { get; set; }
    public string Language { get; set; } = "en";
    public string Version { get; set; } = "1.0";
    public string Content { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
