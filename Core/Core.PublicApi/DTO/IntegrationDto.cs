using System.ComponentModel.DataAnnotations;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
namespace VatanAI.Core.PublicApi.Dto;

public class IntegrationDto
{
    public string Name { get; set; }
    public string Headline { get; set; }
    public string? Description { get; set; }
    public IntegrationKey Key { get; set; }
    public string? Icon { get; set; }
}

/// <summary>
/// Integration DTO for administrator users
/// </summary>
public class IntegrationAdminDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Headline { get; set; }
    public string? Description { get; set; }
    public IntegrationKey Key { get; set; }
    public string? Icon { get; set; }
    public int DisplayOrder { get; set; }
    public bool Enabled { get; set; }
    public string? Configuration { get; set; }
    public int InstanceCount { get; set; }
}


public class IntegrationUpdateDto
{
    public int Id { get; set; }

    [MaxLength(200)]
    public string Name { get; set; }

    [MaxLength(200)]
    public string Headline { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    [MaxLength(35)]
    public string? Icon { get; set; }
    public int DisplayOrder { get; set; }
    public bool Enabled { get; set; }
    public string? Configuration { get; set; }
}
