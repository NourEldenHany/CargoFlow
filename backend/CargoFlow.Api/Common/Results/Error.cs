namespace CargoFlow.Api.Common.Results;

public sealed record Error(string Code, string Title, ErrorType Type);
