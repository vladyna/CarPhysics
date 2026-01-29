using UnityEngine;
using CarPhysics.Interfaces;
    
namespace CarPhysics.Player
{

    public class InteractionManager : MonoBehaviour
    {
        [Header("Detection Settings")]
        [SerializeField] private float _interactionRange = 3f;
        [SerializeField] private LayerMask _interactableLayers;

        private PlayerController _player;
        private IInteractable _nearestInteractable;

        public IInteractable NearestInteractable => _nearestInteractable;

        public void Initialize(PlayerController player)
        {
            _player = player;
        }

        public void Tick()
        {
            DetectInteractables();
        }

        private void DetectInteractables()
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, _interactionRange, _interactableLayers);

            IInteractable closest = null;
            float closestDistance = _interactionRange;

            foreach (var hit in hits)
            {
                var interactable = hit.GetComponentInParent<IInteractable>();
                
                if (interactable != null && interactable.CanInteract())
                {
                    float distance = Vector3.Distance(transform.position, hit.transform.position);
                    
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closest = interactable;
                    }
                }
            }

            _nearestInteractable = closest;
        }

        public void TryInteract()
        {
            if (_nearestInteractable != null && _nearestInteractable.CanInteract())
            {
                _nearestInteractable.Interact(_player);
                Debug.Log($"[InteractionManager] Interacted with: {_nearestInteractable.GetInteractionPrompt()}");
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = _nearestInteractable != null ? Color.green : Color.yellow;
            Gizmos.DrawWireSphere(transform.position, _interactionRange);
        }
    }
}
