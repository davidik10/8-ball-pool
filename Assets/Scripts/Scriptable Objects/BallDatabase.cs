using UnityEngine;

[CreateAssetMenu(fileName = "Ball Database", menuName = "Pool/Ball Database")]
public class BallDatabase : ScriptableObject
{
    public BallData[] balls;

    public BallData GetBall(int number)
    {
        foreach (BallData ball in balls)
        {
            if (ball.ballNumber == number)
            {
                return ball;
            }
        }

        return null;
    }

}