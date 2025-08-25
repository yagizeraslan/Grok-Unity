namespace YagizEraslan.Grok.Unity
{
    public enum GrokModel
    {
        Grok_1,
        Grok_1_Mini,
        Grok_2
    }

    public static class GrokModelExtensions
    {
        public static string ToModelString(this GrokModel model)
        {
            return model switch
            {
                GrokModel.Grok_1 => "grok-1",
                GrokModel.Grok_1_Mini => "grok-1-mini",
                GrokModel.Grok_2 => "grok-2",
                _ => "grok-1"
            };
        }
    }
}