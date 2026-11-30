using UnityEngine;

namespace Playable.TowerShoot
{
    /// <summary>
    /// Ép 2 tay nhân vật cầm bazooka: mỗi frame (sau Animator) duỗi thẳng cẳng tay rồi xoay bắp tay để
    /// đầu bàn tay chạm điểm cầm trên súng. Điểm cầm là con của súng nên tay bám theo cả lúc giật.
    /// </summary>
    public sealed class ArmPose : MonoBehaviour
    {
        [System.Serializable]
        public sealed class Arm
        {
            public Transform Upper;
            public Transform Lower;
            public Transform End;
            public Transform Grip;
        }

        [SerializeField] private Arm _right = new Arm();
        [SerializeField] private Arm _left = new Arm();

        private void LateUpdate()
        {
            Solve(_right);
            Solve(_left);
        }

        private static void Solve(Arm arm)
        {
            if (arm == null || arm.Upper == null || arm.Lower == null || arm.End == null || arm.Grip == null) return;
            Vector3 upperDir = arm.Lower.position - arm.Upper.position;
            Vector3 lowerDir = arm.End.position - arm.Lower.position;
            arm.Lower.rotation = Quaternion.FromToRotation(lowerDir, upperDir) * arm.Lower.rotation;
            Vector3 reach = arm.End.position - arm.Upper.position;
            arm.Upper.rotation = Quaternion.FromToRotation(reach, arm.Grip.position - arm.Upper.position) * arm.Upper.rotation;
        }
    }
}
