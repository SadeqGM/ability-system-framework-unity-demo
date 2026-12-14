using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace UltimateArcadeShooter
{
    public class GameControl : MonoBehaviour
    {
        public static GameControl m_Current;


        [HideInInspector]
        public bool m_Pausesd = false;


        public const int State_Start = 0;
        public const int State_Gameplay = 1;
        public const int State_Lose = 2;
        public const int State_Win = 3;

        [HideInInspector]
        public int m_GameState = 0;

        public string endSceneName;
        void Awake()
        {
            m_Current = this;

        }
        // Start is called before the first frame update
        void Start()
        {

            m_GameState = State_Gameplay;

        }

        private void OnEnable()
        {
            GameEventsSystem.OnPlayerDead += HandlePlayerDeath;
        }

        private void OnDisable()
        {
            GameEventsSystem.OnPlayerDead -= HandlePlayerDeath;
        }

        // Update is called once per frame
        void Update()
        {
          
        }

        void FixedUpdate()
        {



        }



        public void HandlePlayerDeath()
        {
            StartCoroutine(Co_HandleGameOver());
        }

        IEnumerator Co_HandleGameOver()
        {
            m_GameState = State_Lose;
            yield return new WaitForSeconds(1);
        }

        public void HandleWin()
        {
            m_GameState = State_Win;

        }
        public void PauseGame()
        {

        }
        public void ResumeGame()
        {

        }
        public void ExitGame()
        {
            m_Pausesd = false;
            Time.timeScale = 1;
            SceneManager.LoadScene("MainMenu");
        }

        public void EndLevel(int waitTime=0)
        {
            if (m_GameState != State_Gameplay)
                return;

            StartCoroutine(Co_EndLevel(waitTime));
        }

        IEnumerator Co_EndLevel(int waitTime=0)
        {
            m_GameState = State_Win;
            
            yield return new WaitForSeconds(waitTime);
            SceneManager.LoadScene(endSceneName);
            yield return new WaitForSeconds(2);

        }

    }
}
