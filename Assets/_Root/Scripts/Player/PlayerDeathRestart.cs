using System.Collections;
using _Root.Scripts.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Root.Scripts.Player
{
    public class PlayerDeathRestart : MonoBehaviour
    {
        [SerializeField] private Health playerHealth;
        [SerializeField] private float delayBeforeReload = 1.5f;
        [SerializeField] private bool requestFadeOutOnDeath = true;

        private void Awake()
        {
            if (playerHealth == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    playerHealth = player.GetComponent<Health>();
            }
        }

        private void OnEnable()
        {
            if (playerHealth != null)
                playerHealth.OnDeath += OnPlayerDied;
        }

        private void OnDisable()
        {
            if (playerHealth != null)
                playerHealth.OnDeath -= OnPlayerDied;
        }

        private void OnPlayerDied()
        {
            StartCoroutine(RestartLevelRoutine());
        }

        private IEnumerator RestartLevelRoutine()
        {
            if (requestFadeOutOnDeath)
                EventBus.RequestFadeOut();

            yield return new WaitForSeconds(delayBeforeReload);

            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
