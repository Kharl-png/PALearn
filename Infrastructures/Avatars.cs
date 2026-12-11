namespace PALearn.Infrastructures
{
    public static class Avatars
    {
        public const string Default = "Avatar1";

        public static readonly IReadOnlyDictionary<string, string> Files =
            new Dictionary<string, string>
            {
                ["Avatar1"] = "~/assets/account/Avatar1.webp",
                ["Avatar2"] = "~/assets/account/Avatar2.webp",
                ["Avatar3"] = "~/assets/account/Avatar3.webp",
                ["Avatar4"] = "~/assets/account/Avatar4.webp",
                ["Avatar5"] = "~/assets/account/Avatar5.webp",
                ["Avatar6"] = "~/assets/account/Avatar6.webp",
                ["Avatar7"] = "~/assets/account/Avatar7.webp",
                ["Avatar8"] = "~/assets/account/Avatar8.webp",
                ["Avatar9"] = "~/assets/account/Avatar9.webp"
            };

        public static string PathFor(string? key) =>
            Files.TryGetValue(key ?? "", out var path) ? path : Files[Default];
    }
}
