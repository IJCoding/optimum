using UnityEngine;

namespace EchoChamber.Data
{
    public enum FragmentType { Evidence, Interpretation, Judgement, Recommendation }

    [CreateAssetMenu(menuName = "Echo Chamber/Sentence Fragment")]
    public sealed class SentenceFragment : ScriptableObject
    {
        [SerializeField] private FragmentType fragmentType;
        [SerializeField, TextArea(2, 5)] private string fragmentText;
        public FragmentType Type => fragmentType;
        public string Text => fragmentText;
    }
}
