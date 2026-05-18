public static class ResourceCounter
{
    // Ressources actuelles
    public static int amount = 0;

    // Sauvegarde du début du niveau
    private static int levelStartAmount = 0;

    // Ajouter des ressources
    public static void Add(int value)
    {
        amount += value;
    }

    // Dépenser des ressources
    public static bool Spend(int value)
    {
        if (amount >= value)
        {
            amount -= value;
            return true;
        }

        return false;
    }

    // Appelé au début d’un niveau
    public static void SaveLevelStart()
    {
        levelStartAmount = amount;
    }

    // Appelé quand le joueur meurt
    public static void RestoreLevelStart()
    {
        amount = levelStartAmount;
    }
}