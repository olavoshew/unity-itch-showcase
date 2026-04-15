using UnityEngine;

namespace CounterweightPipeline.Building
{
    public enum SocketDirection
    {
        Bidirectional,
        In,
        Out
    }

    /// <summary>
    /// Placed on child transforms of each pipe piece to define connection points.
    /// Flow passes between aligned sockets. Alignment depends on proximity and facing.
    /// </summary>
    public class ConnectionSocket : MonoBehaviour
    {
        [SerializeField] private SocketDirection direction = SocketDirection.Bidirectional;

        public SocketDirection Direction => direction;
        public ConnectionSocket ConnectedTo { get; set; }
        public PieceDefinition OwnerPiece { get; private set; }

        public bool IsConnected => ConnectedTo != null;

        private void Awake()
        {
            OwnerPiece = GetComponentInParent<PieceDefinition>();
        }

        /// <summary>
        /// Check if this socket is close enough and facing-aligned to another socket.
        /// Sockets should face toward each other (opposing directions) to connect.
        /// </summary>
        public bool IsAligned(ConnectionSocket other, float distanceTolerance, float angleTolerance)
        {
            if (other == null) return false;
            if (other.OwnerPiece == OwnerPiece) return false;

            float dist = Vector3.Distance(transform.position, other.transform.position);
            if (dist > distanceTolerance) return false;

            // Sockets connect when facing each other: their forward vectors should be roughly opposite
            float angle = Vector3.Angle(transform.forward, -other.transform.forward);
            if (angle > angleTolerance) return false;

            // Direction compatibility
            if (direction == SocketDirection.Out && other.direction == SocketDirection.Out) return false;
            if (direction == SocketDirection.In && other.direction == SocketDirection.In) return false;

            return true;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = IsConnected ? Color.green : Color.yellow;
            Gizmos.DrawWireSphere(transform.position, 0.1f);
            Gizmos.DrawRay(transform.position, transform.forward * 0.3f);
        }
    }
}
