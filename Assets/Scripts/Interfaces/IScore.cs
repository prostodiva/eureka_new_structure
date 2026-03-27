
public interface IScore
{
    int currentScore { get; }
    void AddScore(int amount);
    void ResetScore(); 
}