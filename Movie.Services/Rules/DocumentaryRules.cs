using Movie.Core.Exceptions;

internal static class DocumentaryRules
{
	public const string GenreName = "Documentary";
	public const int MaxActors = 10;
	public const int MaxBudget = 1_000_000;

	public static void Validate(string? genreName, int actorCount, decimal? budget)
	{
		if (!string.Equals(genreName, GenreName, StringComparison.OrdinalIgnoreCase))
			return;

		if (actorCount > MaxActors && budget > MaxBudget)
			throw new BadRequestException(
				$"A documentary cannot have more than {MaxActors} actors or a budget over {MaxBudget}.");
	}
}