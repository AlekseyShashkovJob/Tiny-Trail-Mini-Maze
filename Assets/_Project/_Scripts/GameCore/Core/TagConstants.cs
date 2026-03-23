namespace GameCore.Core
{
    public enum Tag
    {
        Wall,
        Door,
        Coin,
        Key
    }

    public static class TagConstants
    {
        public static string Get(Tag tag)
        {
            return tag.ToString();
        }
    }
}