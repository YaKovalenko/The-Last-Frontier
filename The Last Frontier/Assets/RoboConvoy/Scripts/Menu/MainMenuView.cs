using UnityEngine;
using UnityEngine.UI;

namespace RoboConvoy
{
    public sealed class MainMenuView : MonoBehaviour
    {
        [SerializeField] private Button play;
        [SerializeField] private Button settings;
        [SerializeField] private GameObject root;

        public Button Play => play;
        public Button Settings => settings;

        public void SetVisible(bool visible) => root.SetActive(visible);
    }
}
