
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
namespace AndroidShooter
{
    public class EnemyDeath : MonoBehaviour
    {
        [SerializeField] private bool destroyOnDeath = true;

        [Header("Death Effects")]
        [SerializeField] private GameObject deathVFX;
        [SerializeField] private AudioClip deathSFX;
        [SerializeField] private Transform effectsPoint;

        [Header("Events")]
        public UnityEvent OnDeathStarted;
        public UnityEvent OnDeathCompleted;

        private bool isDead;

        public bool IsDead => isDead;

        private void Awake()
        {
            if (effectsPoint == null)
                effectsPoint = transform;
        }

        public void Die()
        {
            if (isDead)
                return;

            isDead = true;

            DisableGameplay();
            PlayDeathEffects();
            DropLoot();

            OnDeathStarted?.Invoke();

            StartCoroutine(DeathRoutine());
        }

        private void DisableGameplay()
        {


        }

        private void DropLoot()
        {
            GetComponent<ItemDrop>().DropItem();
        }

        private void PlayDeathEffects()
        {
            if (deathVFX != null)
            {
                Instantiate(
                    deathVFX,
                    effectsPoint.position,
                    effectsPoint.rotation
                );
            }

            if (deathSFX != null)
            {
                AudioSource.PlayClipAtPoint(
                    deathSFX,
                    effectsPoint.position
                );
            }
        }

        private IEnumerator DeathRoutine()
        {
            yield return new WaitForSeconds(.1f);
            OnDeathCompleted?.Invoke();

            if (destroyOnDeath)
                Destroy(gameObject);
            else
                gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            isDead = false;
        }
    }
}