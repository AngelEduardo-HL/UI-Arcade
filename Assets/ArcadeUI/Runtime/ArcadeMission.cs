using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Arcade.UI
{
    public enum ObjectiveKind { Depot, Turret }

    [Serializable]
    public sealed class FlightObjective
    {
        public string id;
        public string label;
        public ObjectiveKind kind;
        public Transform anchor;
        public Vector2 demoViewportPosition;
    }

    public sealed class ArcadeMission : MonoBehaviour
    {
        [SerializeField] AircraftSelection selection;
        [SerializeField] FlightHud hud;
        [SerializeField] MissionResults results;
        [SerializeField] FlightTelemetry telemetry;
        [SerializeField] Camera flightCamera;
        [SerializeField] Transform baseAnchor;
        [SerializeField] FlightObjective[] objectives = Array.Empty<FlightObjective>();
        [SerializeField] bool demonstration = true;
        [SerializeField] DemoFlight demoFlight;
        [SerializeField] UnityEvent missionStarted;
        [SerializeField] UnityEvent missionCompleted;
        [SerializeField] UnityEvent menuOpened;

        readonly List<FlightObjective> activeObjectives = new();
        readonly HashSet<string> objectiveIds = new(StringComparer.Ordinal);
        readonly HashSet<string> destroyed = new(StringComparer.Ordinal);
        bool inFlight;
        bool simulating;
        FlightTelemetry missionTelemetry;
        float elapsed;
        int? score;
        int depotTotal;
        int turretTotal;
        int depotsDestroyed;
        int turretsDestroyed;

        public AircraftProfile SelectedAircraft => selection.Selected;
        public bool InFlight => inFlight;
        public int TargetsRemaining => activeObjectives.Count - destroyed.Count;

        void Awake()
        {
            selection.Setup(demonstration);
            selection.StartButton.onClick.AddListener(StartMission);
            results.RetryButton.onClick.AddListener(StartMission);
            results.MenuButton.onClick.AddListener(OpenMenu);
            hud.MenuButton.onClick.AddListener(OpenMenu);
        }

        void Start() => OpenMenu();

        void LateUpdate()
        {
            if (!inFlight)
                return;

            elapsed += Time.unscaledDeltaTime;
            hud.UpdateFlight(missionTelemetry, elapsed);
            UpdateMarker();
        }

        public void StartMission()
        {
            if (inFlight || SelectedAircraft == null)
                return;

            activeObjectives.Clear();
            objectiveIds.Clear();
            destroyed.Clear();
            depotTotal = 0;
            turretTotal = 0;
            depotsDestroyed = 0;
            turretsDestroyed = 0;
            elapsed = 0f;
            score = null;

            foreach (var objective in objectives)
            {
                if (objective == null || string.IsNullOrWhiteSpace(objective.id) || !objectiveIds.Add(objective.id))
                    continue;
                activeObjectives.Add(objective);
                if (objective.kind == ObjectiveKind.Depot)
                    depotTotal++;
                else
                    turretTotal++;
            }

            simulating = demonstration && demoFlight != null;
            missionTelemetry = simulating ? demoFlight.Telemetry : telemetry;
            inFlight = true;
            SetView(hud.gameObject, null);
            hud.SetDemonstration(simulating);
            if (simulating)
                demoFlight.Begin(this, SelectedAircraft, activeObjectives.Count);
            missionStarted?.Invoke();
            UpdateObjectives();
            hud.UpdateFlight(missionTelemetry, elapsed);
            UpdateMarker();
        }

        public void OpenMenu()
        {
            inFlight = false;
            demoFlight?.Stop();
            SetView(selection.gameObject, selection.StartButton.gameObject);
            menuOpened?.Invoke();
        }

        public void NotifyObjectiveDestroyed(string id) => RecordObjective(id);
        public void NotifyReturnToBase() => ConfirmReturnToBase();
        public void ReportScore(int points)
        {
            if (inFlight)
                score = points;
        }

        internal bool RecordNextObjective()
        {
            var objective = NextObjective();
            return objective != null && RecordObjective(objective.id);
        }

        bool RecordObjective(string id)
        {
            if (!inFlight || !objectiveIds.Contains(id) || !destroyed.Add(id))
                return false;

            var target = activeObjectives.Find(item => item.id == id);
            if (target.kind == ObjectiveKind.Depot)
                depotsDestroyed++;
            else
                turretsDestroyed++;
            UpdateObjectives();
            return true;
        }

        void ConfirmReturnToBase()
        {
            if (!inFlight || activeObjectives.Count == 0 || TargetsRemaining != 0)
                return;

            inFlight = false;
            demoFlight?.Stop();
            results.Show(depotsDestroyed, depotTotal, turretsDestroyed, turretTotal,
                elapsed, missionTelemetry.Integrity, score);
            SetView(results.gameObject, results.RetryButton.gameObject);
            missionCompleted?.Invoke();
        }

        void UpdateObjectives() => hud.SetObjectives(depotsDestroyed, depotTotal, turretsDestroyed,
            turretTotal, activeObjectives.Count > 0 && TargetsRemaining == 0);

        FlightObjective NextObjective() => activeObjectives.Find(objective => !destroyed.Contains(objective.id));

        void UpdateMarker()
        {
            var target = NextObjective();
            if (target == null && activeObjectives.Count == 0)
            {
                hud.HideMarker();
                return;
            }

            string label = target == null ? "Base" : target.label;
            if (simulating)
            {
                hud.ShowMarker(label, target == null ? new Vector2(.43f, .53f) : target.demoViewportPosition);
                return;
            }

            Transform anchor = target == null ? baseAnchor : target.anchor;
            if (anchor == null || flightCamera == null)
            {
                hud.HideMarker();
                return;
            }

            Vector3 viewport = flightCamera.WorldToViewportPoint(anchor.position);
            if (viewport.z <= 0f || viewport.x is < .02f or > .98f || viewport.y is < .02f or > .98f)
                hud.HideMarker();
            else
                hud.ShowMarker(label, viewport);
        }

        void SetView(GameObject visible, GameObject focus)
        {
            selection.gameObject.SetActive(visible == selection.gameObject);
            hud.gameObject.SetActive(visible == hud.gameObject);
            results.gameObject.SetActive(visible == results.gameObject);
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(null);
            if (focus != null)
                StartCoroutine(FocusNextFrame(focus));
        }

        static IEnumerator FocusNextFrame(GameObject focus)
        {
            yield return null;
            if (focus.activeInHierarchy && EventSystem.current != null &&
                EventSystem.current.currentSelectedGameObject == null)
                EventSystem.current.SetSelectedGameObject(focus);
        }
    }
}
