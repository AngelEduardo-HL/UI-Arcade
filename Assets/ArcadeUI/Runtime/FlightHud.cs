using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Arcade.UI
{
    public sealed class FlightHud : MonoBehaviour
    {
        static readonly string[] Directions = { "N", "NE", "E", "SE", "S", "SO", "O", "NO" };

        [SerializeField] GameObject demonstrationArt;
        [SerializeField] GameObject demonstrationHelp;
        [SerializeField] TMP_Text depots;
        [SerializeField] TMP_Text turret;
        [SerializeField] TMP_Text missionHint;
        [SerializeField] TMP_Text timer;
        [SerializeField] TMP_Text fuel;
        [SerializeField] TMP_Text integrity;
        [SerializeField] TMP_Text ammunition;
        [SerializeField] TMP_Text heading;
        [SerializeField] TMP_Text speed;
        [SerializeField] TMP_Text altitude;
        [SerializeField] InstrumentFace speedFace;
        [SerializeField] InstrumentFace altitudeFace;
        [SerializeField] InstrumentFace attitudeFace;
        [SerializeField] RectTransform marker;
        [SerializeField] TMP_Text markerLabel;
        [SerializeField] Button menuButton;
        [SerializeField, Min(1f)] float speedScale = 180f;
        [SerializeField, Min(1f)] float altitudeScale = 600f;

        bool demonstration;
        int shownSecond = -1;

        public Button MenuButton => menuButton;

        public void SetDemonstration(bool enabled)
        {
            demonstration = enabled;
            demonstrationArt.SetActive(enabled);
            demonstrationHelp.SetActive(enabled);
            shownSecond = -1;
        }

        public void SetObjectives(int depotsDestroyed, int depotTotal, int turretsDestroyed, int turretTotal, bool returnReady)
        {
            depots.SetText("Depósitos destruidos  {0}/{1}", depotsDestroyed, depotTotal);
            turret.SetText("Torreta AA  {0}/{1}     ·     Total  {2}/{3}",
                turretsDestroyed, turretTotal, depotsDestroyed + turretsDestroyed, depotTotal + turretTotal);
            missionHint.text = returnReady
                ? demonstration ? "Enter  ·  Regresar a la base" : "Regresa a la base"
                : "Regreso a base pendiente";
        }

        public void UpdateFlight(FlightTelemetry telemetry, float elapsed)
        {
            int second = Mathf.FloorToInt(elapsed);
            if (shownSecond != second)
            {
                timer.text = FlightTime.Format(elapsed);
                shownSecond = second;
            }

            SetPercent(fuel, telemetry.Fuel);
            SetPercent(integrity, telemetry.Integrity);
            if (telemetry.Ammunition is int rounds)
                ammunition.SetText("{0:0}", rounds);
            else
                ammunition.text = "—";

            if (telemetry.ReadPose() is not FlightPose pose)
            {
                heading.text = "—";
                speed.text = "—";
                altitude.text = "—";
                speedFace.ClearReading();
                altitudeFace.ClearReading();
                attitudeFace.ClearReading();
                return;
            }

            int bearing = Mathf.RoundToInt(pose.Heading) % 360;
            heading.text = $"{Directions[((bearing + 22) / 45) % Directions.Length]}   {bearing:000}°";
            speed.SetText("{0:0} km/h", pose.Speed);
            altitude.SetText("{0:0} m", pose.Altitude);
            speedFace.SetScale(pose.Speed / speedScale);
            altitudeFace.SetScale(pose.Altitude / altitudeScale);
            attitudeFace.SetAttitude(pose.Pitch, pose.Roll);
        }

        public void ShowMarker(string label, Vector2 position)
        {
            marker.gameObject.SetActive(true);
            markerLabel.text = label;
            marker.anchorMin = position;
            marker.anchorMax = position;
            marker.anchoredPosition = Vector2.zero;
        }

        public void HideMarker() => marker.gameObject.SetActive(false);

        static void SetPercent(TMP_Text text, float? percent)
        {
            if (percent is float value)
                text.SetText("{0:0}%", value);
            else
                text.text = "—";
        }
    }

    static class FlightTime
    {
        public static string Format(float elapsed)
        {
            int seconds = Mathf.Max(0, Mathf.FloorToInt(elapsed));
            return $"{seconds / 60:00}:{seconds % 60:00}";
        }
    }
}
