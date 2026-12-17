using Hutch.Relay.Config;
using Hutch.Relay.Config.Beacon;
using Hutch.Relay.Constants;
using Hutch.Relay.Models.Beacon;
using Hutch.Relay.Services;
using Hutch.Relay.Services.Contracts;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.FeatureManagement.Mvc;

namespace Hutch.Relay.Controllers.Beacon;

[ApiExplorerSettings(GroupName = ApiExplorerGroups.BeaconName)]
[FeatureGate(Features.Beacon)]
[EnableCors(CorsPolicyNames.BrowserClient)]
[ApiController]
[Route($"{BeaconApiConstants.RoutePrefix}/[controller]")]
public class IndividualsController(
  IndividualsQueryService individuals,
  IFilteringTermsService filteringTerms,
  IOptions<RelayBeaconOptions> options) : ControllerBase
{
  private readonly RelayBeaconOptions _options = options.Value;

  /// <summary>
  /// Return a Summary of Individuals matching the provided filter criteria.
  /// </summary>
  /// <param name="filters">Filtering terms to match against</param>
  /// <param name="skip">Results records to skip; ignored by Relay due to lack of granularity support.</param>
  /// <param name="limit">Results records to return; ignored by Relay due to lack of granularity support.</param>
  /// <param name="requestedSchema">Schema for returned results records; ignored by Relay due to lack of granularity support.</param>
  /// <returns></returns>
  [HttpGet]
  public async Task<EntryTypeResponse> GetIndividuals(
    [FromQuery] List<string> filters,
    [FromQuery] int skip = 0,
    [FromQuery] int limit = 0,
    [FromQuery] string requestedSchema = "")
  {
    var granularity = _options.SecurityAttributes.DefaultGranularity;

    ReturnedSchema schema = new()
    {
      EntityType = "Individual",
      Schema = $"ga4gh-beacon-individual-v{BeaconApiConstants.SpecVersion}"
    };

    // prep response meta based on config and request
    EntryTypeMeta meta = new()
    {
      BeaconId = _options.Info.Id,
      ReceivedRequestSummary = new()
      {
        Filters = filters,
        Granularity = granularity.ToString(),
        Schemas = { schema },
      },
      ReturnedSchemas = { schema },
      ReturnedGranularity = granularity.ToString(),
    };

    var matchedTerms = await filteringTerms.Find(filters);

    if (matchedTerms.Count == 0) // nothing matched; make sure we even have cached terms
    {
      if (!await filteringTerms.Any()) await filteringTerms.RequestUpdatedTerms();
    }

    if (matchedTerms.Count != filters.Count) // Beacon terms rules are always AND, so any missing term means false
    {
      return new()
      {
        Meta = meta,
        ResponseSummary = individuals.GetEmptySummary()
      };
    }

    // Boolean matches don't require a downstream query as we don't need the exact count
    if (granularity == Granularity.boolean)
      return new()
      {
        Meta = meta,
        ResponseSummary = individuals.GetResultsSummary(1) // we know it's true; the count is irrelevant
      };

    // try and queue downstream for the query 
    var queueName = await individuals.EnqueueDownstream(matchedTerms);
    if (queueName is null)
      return new()
      {
        Meta = meta,
        ResponseSummary = individuals.GetEmptySummary()
      };

    var results = await individuals.AwaitResults(queueName);

    return new()
    {
      Meta = meta,
      ResponseSummary = results
    };
  }

  [HttpGet("filtering_terms")]
  public async Task<FilteringTermsResponse> GetIndividualsFilteringTerms(int skip = 0, int limit = 10)
  {
    var terms = await filteringTerms.List(skip, limit);

    return new()
    {
      Meta = new()
      {
        BeaconId = _options.Info.Id,
        ReturnedSchemas = {
          new() {
            EntityType = "filteringTerm",
            Schema = "https://raw.githubusercontent.com/ga4gh-beacon/beacon-framework-v2/main/definitions/FilteringTerm"
          }
        }
      },
      Response = new() {
        FilteringTerms = terms
      }
    };
  }
}
