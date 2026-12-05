using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Arcade.UI
{
    public sealed class MissionResults : MonoBehaviour
    {
        [SerializeField] TMP_Text depotCount;
        [SerializeField] TMP_Text turretCount;
        [SerializeField] TMP_Text destroyed;
        [SerializeField] TMP_Text total;
        [SerializeField] TMP_Text elapsed;
        [SerializeField] TMP_Text integrity;
        [SerializeField] TMP_Text score;
        [SerializeField] GameObject scoreRow;
        [SerializeField] Button retryButton;
        [SerializeField] Button menuButton;

        public Button RetryButton => retryButton;
        public Button MenuButton => menuButton;

        public void Show(int depotsDestroyed, int depotTotal, int turretsDestroyed, int turretTotal,
            float seconds, float? remainingIntegrity, int? points)
        {
            depotCount.SetText("{0}/{1}", depotsDestroyed, depotTotal);
            turretCount.SetText("{0}/{1}", turretsDestroyed, turretTotal);
            destroyed.SetText("{0}", depotsDestroyed + turretsDestroyed);
            total.SetText("{0}", depotTotal + turretTotal);
            elapsed.text = FlightTime.Format(seconds);
            integrity.text = remainingIntegrity is float amount ? $"{amount:0}%" : "—";
            scoreRow.SetActive(points.HasValue);
            if (points is int value)
                score.SetText("{0}", value);
        }
    }
}
