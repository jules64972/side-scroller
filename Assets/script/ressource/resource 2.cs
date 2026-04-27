public static class ResourceCounter
{
    public static int amount = 0;

    public static void Add(int value)
    {
        amount += value;
    }

    public static bool Spend(int value)
    {
        if (amount >= value)
        {
            amount -= value;
            return true;
        }
        return false;
    }
}
