using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Arcade.UI
{
    public sealed class AircraftOption : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] TMP_Text title;
        [SerializeField] TMP_Text description;
        [SerializeField] Image thumbnail;
        [SerializeField] Image outline;
        [SerializeField] Image background;
        [SerializeField] GameObject selectedStripe;
        [SerializeField] Color selectedBackground;
        [SerializeField] Color selectedOutline;
        Color defaultBackground;
        Color defaultOutline;

        public Button Button => button;

        public void Bind(AircraftProfile profile)
        {
            defaultBackground = background.color;
            defaultOutline = outline.color;
            title.text = profile.MenuName;
            description.text = profile.Description;
            if (thumbnail != null)
            {
                thumbnail.sprite = profile.Preview;
                thumbnail.enabled = profile.Preview != null;
            }
        }

        public void SetSelected(bool selected)
        {
            background.color = selected ? selectedBackground : defaultBackground;
            outline.color = selected ? selectedOutline : defaultOutline;
            selectedStripe.SetActive(selected);
        }
    }
}
