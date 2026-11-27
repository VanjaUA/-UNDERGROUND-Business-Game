#region

using UnityEngine;

#endregion

namespace UndergroundBusinessGame.Gameplay
{
    public class CellView : MonoBehaviour
    {
        [SerializeField] private MeshRenderer meshRenderer;

        public Vector3 Position => transform.position;

        private void Awake()
        {
            if (meshRenderer == null)
            {
                meshRenderer = GetComponentInChildren<MeshRenderer>();
            }
        }

        public void SetColor(Color color)
        {
            if (meshRenderer != null)
            {
                meshRenderer.material.color = color;
            }
        }
    }
}