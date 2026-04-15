using UnityEngine;
using CounterweightPipeline.Building;

namespace CounterweightPipeline.Physics
{
    /// <summary>
    /// Creates ConfigurableJoints between connected pieces for structural behavior.
    /// Joints allow slight flex and sag under weight, which is the core structural
    /// response that makes the mechanic work.
    /// 
    /// Joint tuning is critical: too stiff = no visible sag, too loose = chaos.
    /// </summary>
    public class StructuralJointManager : MonoBehaviour
    {
        [Header("Joint Settings")]
        [SerializeField] private float springForce = 400f;
        [SerializeField] private float damperForce = 80f;
        [SerializeField] private float angularSpring = 300f;
        [SerializeField] private float angularDamper = 60f;
        [SerializeField] private float linearLimit = 0.15f;
        [SerializeField] private float angularLimit = 15f;

        /// <summary>
        /// Called after placement. Finds sockets on this piece that connect
        /// to sockets on other placed pieces, and creates joints between them.
        /// </summary>
        public void CreateJointsToNeighbors(PipeNetwork network)
        {
            var piece = GetComponent<PieceDefinition>();
            if (piece == null) return;

            foreach (var socket in piece.Sockets)
            {
                if (socket.ConnectedTo == null) continue;

                var neighborPiece = socket.ConnectedTo.OwnerPiece;
                if (neighborPiece == null) continue;

                var neighborRb = neighborPiece.GetComponent<Rigidbody>();
                if (neighborRb == null) continue;

                CreateJoint(neighborRb, socket.transform.position);
            }
        }

        /// <summary>
        /// Creates a ConfigurableJoint to an anchor point (fixed world geometry).
        /// Used for pieces placed on anchor surfaces.
        /// </summary>
        public void CreateAnchorJoint(Vector3 anchorWorldPos)
        {
            // Joint to world (no connected body) acts as a fixed anchor
            CreateJoint(null, anchorWorldPos);
        }

        private void CreateJoint(Rigidbody connectedBody, Vector3 worldAnchor)
        {
            var joint = gameObject.AddComponent<ConfigurableJoint>();
            joint.connectedBody = connectedBody;

            // Anchor at the socket/connection point
            joint.anchor = transform.InverseTransformPoint(worldAnchor);
            joint.autoConfigureConnectedAnchor = false;
            if (connectedBody != null)
                joint.connectedAnchor = connectedBody.transform.InverseTransformPoint(worldAnchor);
            else
                joint.connectedAnchor = worldAnchor;

            // Linear motion: limited with spring (allows small displacement under load)
            var linearLimitSetting = new SoftJointLimit { limit = linearLimit };
            joint.linearLimit = linearLimitSetting;
            joint.xMotion = ConfigurableJointMotion.Limited;
            joint.yMotion = ConfigurableJointMotion.Limited;
            joint.zMotion = ConfigurableJointMotion.Limited;

            var linearDrive = new JointDrive
            {
                positionSpring = springForce,
                positionDamper = damperForce,
                maximumForce = float.MaxValue
            };
            joint.xDrive = linearDrive;
            joint.yDrive = linearDrive;
            joint.zDrive = linearDrive;

            // Angular motion: limited with spring (allows slight tilt/sag)
            var angularLimitSetting = new SoftJointLimit { limit = angularLimit };
            joint.lowAngularXLimit = new SoftJointLimit { limit = -angularLimit };
            joint.highAngularXLimit = angularLimitSetting;
            joint.angularYLimit = angularLimitSetting;
            joint.angularZLimit = angularLimitSetting;
            joint.angularXMotion = ConfigurableJointMotion.Limited;
            joint.angularYMotion = ConfigurableJointMotion.Limited;
            joint.angularZMotion = ConfigurableJointMotion.Limited;

            var angularDrive = new JointDrive
            {
                positionSpring = angularSpring,
                positionDamper = angularDamper,
                maximumForce = float.MaxValue
            };
            joint.angularXDrive = angularDrive;
            joint.angularYZDrive = angularDrive;

            // Stability settings
            joint.enablePreprocessing = false; // Prevents Unity joint instability
            joint.breakForce = float.PositiveInfinity;
            joint.breakTorque = float.PositiveInfinity;
        }
    }
}
