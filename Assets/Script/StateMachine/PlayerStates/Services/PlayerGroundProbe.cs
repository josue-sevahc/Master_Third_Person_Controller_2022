using UnityEngine;

namespace MasterController.FSM.PlayerFSM
{
    /// <summary>
    /// Consultas físicas compartilhadas do personagem. Não mantém estado e não
    /// depende da máquina de estados, o que permite extrair a detecção de solo
    /// sem alterar referências serializadas existentes.
    /// </summary>
    public static class PlayerGroundProbe
    {
        public static bool TryGetGround(
            Rigidbody playerRigidbody,
            CapsuleCollider capsuleCollider,
            float radiusMultiplier,
            float bufferDistance,
            out RaycastHit hit)
        {
            float radius = capsuleCollider.radius * radiusMultiplier;
            float distance = capsuleCollider.height / 2.0f + bufferDistance;
            return Physics.SphereCast(playerRigidbody.position, radius, Vector3.down, out hit, distance);
        }

        public static bool TryGetSlope(
            Rigidbody playerRigidbody,
            CapsuleCollider capsuleCollider,
            float extraDistance,
            out RaycastHit hit,
            out float angle)
        {
            if (Physics.Raycast(playerRigidbody.position, Vector3.down, out hit, capsuleCollider.height / 2.0f + extraDistance))
            {
                angle = Vector3.Angle(Vector3.up, hit.normal);
                return angle > 0.0f;
            }

            angle = 0.0f;
            return false;
        }
    }
}
