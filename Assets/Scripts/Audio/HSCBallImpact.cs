using UnityEngine;
public class HSCBallImpact : MonoBehaviour
{
    public HSCFeedback owner;
    void OnCollisionEnter(Collision collision)
    { if(owner) owner.Impact(collision.relativeVelocity.magnitude); }
}
