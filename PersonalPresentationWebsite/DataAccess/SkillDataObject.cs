namespace PersonalPresentationWebsite.DataAccess
{
    public sealed class SkillDataObject
    {
        public string Key { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string? PopupName { get; set; }

        public string? Description { get; set; }

        public int? Level { get; set; }

        public string? LevelText { get; set; }

        public string? Value { get; set; }
    }
}
