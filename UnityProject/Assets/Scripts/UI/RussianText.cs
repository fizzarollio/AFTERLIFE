using UnityEngine;
using UnityEngine.UI;

namespace Vexora.UI
{
    [RequireComponent(typeof(Text))]
    public sealed class RussianText : MonoBehaviour
    {
        [SerializeField, TextArea] private string value = "ВЕХОРА";
        private Text label;
        private void Awake() { label = GetComponent<Text>(); label.text = value; }
        public void SetText(string russianValue)
        {
            if (label == null) label = GetComponent<Text>();
            label.text = russianValue ?? string.Empty;
        }
    }
}