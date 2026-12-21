using UnityEngine;

public class AIKeeperHitbox : MonoBehaviour
{
    private GoalkeeperChallengeManager manager;

    public void Initialize(
        GoalkeeperChallengeManager challengeManager)
    {
        manager = challengeManager;
    }

    private void OnCollisionEnter(Collision collision)
    {
        RegisterContact(collision);
    }

    private void OnCollisionStay(Collision collision)
    {
        RegisterContact(collision);
    }

    private void RegisterContact(Collision collision)
    {
        if (manager == null)
            return;

        ShootingBallController ball =
            collision.gameObject.GetComponentInParent
                <ShootingBallController>();

        if (ball != null && ball.IsShot)
        {
            manager.RegisterGoalkeeperContact(ball);
        }
    }
}