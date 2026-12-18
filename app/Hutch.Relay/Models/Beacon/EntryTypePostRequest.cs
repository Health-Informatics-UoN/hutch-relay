using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Hutch.Relay.Models.Beacon;

public class EntryTypePostRequest
{
  [JsonPropertyName("$schema")]
  public string? Schema { get; set; }

  [Required]
  public required EntryTypePostMeta Meta { get; set; }

  public EntryTypePostQuery? Query { get; set; }
}

public class EntryTypePostMeta
{
  [JsonPropertyName("$schema")]
  public string? Schema { get; set; }

  [Required]
  public required string ApiVersion { get; set; }

  public List<RequestedSchema>? RequestedSchemas { get; set; }
}

public class EntryTypePostQuery
{
  
  public List<EntryTypePostFilter>? Filters { get; set; }
  [Required]
  [RegularExpression("^(ALL|HIT|MISS|NONE)$")]
  public string IncludeResultsetResponses { get; set; } = "HIT";
  public Pagination? Pagination { get; set; }
  public Dictionary<string, JsonElement>? RequestParameters { get; set; }
  
  [RegularExpression("^(boolean|count|record)$")]
  public string? RequestedGranularity { get; set; }

  public bool TestMode { get; set; } = false;
}

/// <summary>
/// Beacon v2 ontology filter fields used by Relay. Relay currently matches by
/// identifier; the other fields are accepted for schema compatibility but are
/// not currently applied to matching.
/// </summary>
public class EntryTypePostFilter
{
  [Required]
  public required string Id { get; set; }

  public string? Scope { get; set; }

  public bool? IncludeDescendantTerms { get; set; }

  public string? Similarity { get; set; }
}
