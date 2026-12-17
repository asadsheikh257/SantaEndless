using UnityEngine;

namespace SantaEndless.Gifts
{
    public sealed class GiftDoor : MonoBehaviour
    {
        [Header("Stable identity in route order, 0 to 9")]
        public int index;
        public string houseId;
        [Range(0,7)] public int resident;
        [Range(0,4)] public int reaction;
        public string family;
        [Header("Sidewalk points ending at Santa's exact stand, in world space")]
        public Transform[] path;
        public Transform faceDoor;
        [Header("Entrance and hand targets")]
        public Transform hinge, knockWrist, behindDoor, greet, exchange;
        public float openDegrees = -94;
        [Header("Use a saved decorated variant and non-shadow-casting bulbs")]
        public GameObject festive;
        public ParticleSystem sparkles;
        [Tooltip("Walk, knock, exchange, thanks and wide Cinemachine shot objects")]
        public GameObject[] views;
        Quaternion closed;
        float length;
        public float Length => length;

        public void Setup(bool delivered)
        {
            closed = hinge.localRotation;
            length = 0f;
            for (int i=1; i<path.Length; ++i) length += Vector3.Distance(path[i-1].position,path[i].position);
            festive.SetActive(delivered);
            foreach (var shot in views) shot.SetActive(false);
        }
        public void Open(float amount)
        {
            hinge.localRotation = closed * Quaternion.Euler(0, openDegrees * amount, 0);
        }
        public void Place(Transform actor, float meters, float turn)
        {
            for (int i=1; i<path.Length; i++)
            {
                Vector3 from = path[i-1].position, to = path[i].position;
                float span = Vector3.Distance(from,to);
                if (meters > span && i < path.Length-1) { meters -= span; continue; }
                float t = Mathf.Clamp01(meters / Mathf.Max(.001f,span));
                Vector3 tangent = Vector3.ProjectOnPlane(to-from,Vector3.up);
                var rotation = tangent.sqrMagnitude > .000001f ? Quaternion.LookRotation(tangent) : path[i].rotation;
                if (i+1 < path.Length)
                {
                    var next = Vector3.ProjectOnPlane(path[i+1].position-to,Vector3.up);
                    if (next.sqrMagnitude > .000001f)
                        rotation=Quaternion.Slerp(rotation, Quaternion.LookRotation(next),GiftTiming.Ease(t,.72f,1f));
                }
                actor.SetPositionAndRotation(Vector3.Lerp(from,to,t), Quaternion.Slerp(rotation,faceDoor.rotation,turn));
                return;
            }
        }
        public bool Bound()
        {
            if (path==null || path.Length<2 || !faceDoor || !hinge || !knockWrist || !behindDoor || !greet ||
                !exchange || !festive || !sparkles || views==null || views.Length!=5 ||
                resident<0 || resident>7 || reaction<0 || reaction>4 || string.IsNullOrWhiteSpace(family)) return false;
            foreach (var p in path) if (!p) return false;
            foreach (var v in views) if (!v) return false;
            return true;
        }
    }
}
