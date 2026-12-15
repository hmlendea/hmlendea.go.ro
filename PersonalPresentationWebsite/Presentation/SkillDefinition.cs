namespace PersonalPresentationWebsite.Presentation
{
    public sealed class SkillDefinition(
        string key,
        string name,
        string? popupName)
    {
        public string Key { get; } = key;

        public string Name { get; } = name;

        public string? PopupName { get; } = popupName;
    }
}
