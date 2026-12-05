using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Arcade.UI
{
    public sealed class AircraftSelection : MonoBehaviour
    {
        [SerializeField] AircraftProfile[] aircraft = Array.Empty<AircraftProfile>();
        [SerializeField] int defaultSelection = 1;
        [SerializeField] AircraftOption optionPrefab;
        [SerializeField] RectTransform catalogue;
        [SerializeField] Image preview;
        [SerializeField] TMP_Text selectedName;
        [SerializeField] TMP_Text selectedDescription;
        [SerializeField] Image speedBar;
        [SerializeField] Image handlingBar;
        [SerializeField] Image durabilityBar;
        [SerializeField] TMP_Text speedLabel;
        [SerializeField] TMP_Text handlingLabel;
        [SerializeField] TMP_Text durabilityLabel;
        [SerializeField] Button startButton;
        [SerializeField] Button backButton;
        [SerializeField] UnityEvent backRequested;
        [SerializeField] GameObject demoHelp;

        AircraftOption[] options;

        public Button StartButton => startButton;
        public AircraftProfile Selected { get; private set; }

        public void Setup(bool demonstration)
        {
            demoHelp.SetActive(demonstration);
            bool hasBack = backRequested != null && backRequested.GetPersistentEventCount() > 0;
            backButton.gameObject.SetActive(hasBack);
            if (hasBack)
                backButton.onClick.AddListener(backRequested.Invoke);

            options = new AircraftOption[aircraft.Length];
            int firstAvailable = -1;
            for (int index = 0; index < aircraft.Length; index++)
            {
                var profile = aircraft[index];
                if (profile == null)
                    continue;

                var option = Instantiate(optionPrefab, catalogue);
                option.Bind(profile);
                int chosen = index;
                option.Button.onClick.AddListener(() => Select(chosen));
                options[index] = option;
                if (firstAvailable < 0)
                    firstAvailable = index;
            }

            if (firstAvailable < 0)
            {
                startButton.interactable = false;
                preview.enabled = false;
                selectedName.text = "Sin aeronaves";
                selectedDescription.text = "Asigna un perfil al catálogo.";
                return;
            }

            bool validDefault = defaultSelection >= 0 && defaultSelection < options.Length && options[defaultSelection] != null;
            Select(validDefault ? defaultSelection : firstAvailable);
        }

        void Select(int index)
        {
            Selected = aircraft[index];
            for (int i = 0; i < options.Length; i++)
                options[i]?.SetSelected(i == index);

            preview.sprite = Selected.Preview;
            preview.enabled = preview.sprite != null;
            selectedName.text = Selected.DisplayName.ToUpperInvariant();
            selectedDescription.text = Selected.Description;
            SetRating(speedBar, speedLabel, Selected.Speed);
            SetRating(handlingBar, handlingLabel, Selected.Handling);
            SetRating(durabilityBar, durabilityLabel, Selected.Durability);
        }

        static void SetRating(Image bar, TMP_Text label, int rating)
        {
            bar.fillAmount = rating / 100f;
            label.text = rating >= 75 ? "Alta" : rating >= 46 ? "Media" : "Baja";
        }
    }
}
