using UnityEngine;

// Receives the animation events baked into the VD killer clips (VDHit / VDEnd) so they do not log errors.
public class AnimEventSink : MonoBehaviour
{
    public void VDHit() { }
    public void VDEnd() { }
}
