namespace SporTotoAsistan.Api.Dto;

public record OddsInputDto(string BookmakerId, double? Odds1, double? OddsX, double? Odds2);

public record MatchSuggestInputDto(string MatchId, List<OddsInputDto>? Odds);

public record SuggestRequestDto(List<MatchSuggestInputDto>? Matches, int? BankoCount);

public record SelectionInputDto(string MatchId, List<string> Signs);

public record SystemGenerateRequestDto(List<SelectionInputDto>? Selections, int MissAllowed);
