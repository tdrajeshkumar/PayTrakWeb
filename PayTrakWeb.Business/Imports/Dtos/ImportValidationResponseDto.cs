namespace PayTrakWeb.Business.Imports.Dtos;

public sealed class ImportValidationResponseDto
{
    public bool IsValid { get; set; }

    public int TotalRows { get; set; }

    public int ValidRows { get; set; }

    public int InvalidRows { get; set; }

    public int DuplicateRows { get; set; }

    public List<string> Errors { get; set; } = [];
}
