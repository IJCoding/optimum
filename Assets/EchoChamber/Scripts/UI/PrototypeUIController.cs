using UnityEngine;
using UnityEngine.UIElements;

namespace EchoChamber.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class PrototypeUIController : MonoBehaviour
    {
        [SerializeField] private StyleSheet stylesheet;
        private Button button;
        private Label status;
        private int checks;

        private void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            if (stylesheet != null && !root.styleSheets.Contains(stylesheet)) root.styleSheets.Add(stylesheet);
            button = root.Q<Button>("check-button");
            status = root.Q<Label>("status");
            if (button == null || status == null)
            {
                Debug.LogError("Prototype UI elements are missing.", this);
                return;
            }
            checks = 0;
            status.text = "Awaiting system check.";
            button.clicked += RunCheck;
        }

        private void OnDisable()
        {
            if (button != null) button.clicked -= RunCheck;
            button = null;
            status = null;
        }

        private void RunCheck()
        {
            checks++;
            status.text = $"System check complete ({checks}).";
        }
    }
}