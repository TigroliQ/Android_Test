public class DodgerAttributes
{
    private int currentHealth;
    private int maximumHealth;
    private int currentScore;

    public DodgerAttributes(int startHealth, int maxHealth, int startScore)
    {
        currentHealth = startHealth;
        maximumHealth = maxHealth;
        currentScore = startScore;
    }

    public int GetCurrentHealth() => currentHealth;
    public int GetMaximumHealth() => maximumHealth;
    public int GetCurrentScore() => currentScore;

    public void SetCurrentHealth(int value) => currentHealth = value;
    public void SetCurrentScore(int value) => currentScore = value;
}