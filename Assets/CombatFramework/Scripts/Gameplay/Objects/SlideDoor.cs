using UnityEngine;
namespace DungeonCrawler
{
    public class SlideDoor : MonoBehaviour
    {
        [SerializeField]
        private Transform doorBase;

        public float SlideSpeed = 1;
        [SerializeField]
        private Vector3 openPosition;
        [SerializeField]
        private Vector3 ClosePosition;

        private bool opened;


        private void Update()
        {
            if (opened)
            {
                doorBase.localPosition = Vector3.Lerp(doorBase.localPosition, openPosition, SlideSpeed * Time.deltaTime);
            }
            else
            {
                doorBase.localPosition = Vector3.Lerp(doorBase.localPosition, ClosePosition, SlideSpeed * Time.deltaTime);
            }
        }
        public void TryOpen()
        {

                Open();
                return;
        }

        public void Open()
        {
            opened = true;
        }

        public void Close()
        {
            opened = false;
        }

       
    }
}