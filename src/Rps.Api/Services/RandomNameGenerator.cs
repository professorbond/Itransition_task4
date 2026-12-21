using Bogus;
using Rps.Domain;

namespace Rps.Api.Services;

public sealed class RandomNameGenerator
{
    private const int MaxAttempts = 500;

    public IReadOnlyList<string> Generate(int count, IReadOnlyCollection<string> existing, string language)
    {
        var locale = Languages.ClosestBuiltIn(language);
        var faker = new Faker(locale);
        var taken = new HashSet<string>(existing, StringComparer.OrdinalIgnoreCase);
        var names = new List<string>(count);

        for (var attempt = 0; names.Count < count && attempt < MaxAttempts; attempt++)
        {
            var name = Compose(faker, locale);
            if (name.Length <= MoveSet.MaxNameLength && taken.Add(name)) names.Add(name);
        }

        return names;
    }

    private static string Compose(Faker faker, string locale)
    {
        var material = faker.Commerce.ProductMaterial();
        var product = faker.Commerce.Product();

        return locale == Languages.Russian
            ? $"{RussianGrammar.Agree(material, product)} {product.ToLowerInvariant()}"
            : $"{material} {product}";
    }
}
