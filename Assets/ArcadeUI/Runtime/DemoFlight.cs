using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Arcade.UI
{
    public sealed class DemoFlight : MonoBehaviour
    {
        [SerializeField] FlightTelemetry telemetry;
        [SerializeField] InputActionReference cyclic;
        [SerializeField] InputActionReference pedals;
        [SerializeField] InputActionReference collective;
        [SerializeField] InputActionReference nextObjective;
        [SerializeField] InputActionReference returnToBase;
        [SerializeField] InputActionReference damage;

        readonly List<InputAction> enabledHere = new();
        ArcadeMission mission;
        float speed;
        float speedLimit;
        float altitude;
        float heading;
        float pitch;
        float roll;
        float fuel;
        float integrity;
        int ammunition;

        public FlightTelemetry Telemetry => telemetry;

        public void Begin(ArcadeMission owner, AircraftProfile aircraft, int targetCount)
        {
            Stop();
            mission = owner;
            speed = 0f;
            speedLimit = Mathf.Lerp(85f, 155f, aircraft.Speed / 100f);
            altitude = 0f;
            heading = 0f;
            pitch = 0f;
            roll = 0f;
            fuel = 100f;
            integrity = 100f;
            ammunition = Mathf.Max(8, targetCount);
            Enable(cyclic);
            Enable(pedals);
            Enable(collective);
            Enable(nextObjective);
            Enable(returnToBase);
            Enable(damage);
            telemetry.BindAircraft(null);
            Publish();
        }

        public void Stop()
        {
            foreach (var action in enabledHere)
                action.Disable();
            enabledHere.Clear();
            mission = null;
        }

        void OnDisable() => Stop();

        void Update()
        {
            if (mission == null)
                return;

            float dt = Time.unscaledDeltaTime;
            Vector2 stick = cyclic.action.ReadValue<Vector2>();
            float twist = pedals.action.ReadValue<float>();
            float lift = collective.action.ReadValue<float>();
            pitch = Mathf.MoveTowards(pitch, -stick.y * 24f, 80f * dt);
            roll = Mathf.MoveTowards(roll, stick.x * 34f, 110f * dt);
            heading += twist * 65f * dt;
            altitude = Mathf.Max(0f, altitude + lift * 68f * dt);
            speed = Mathf.MoveTowards(speed, stick.y > 0f ? stick.y * speedLimit : 0f, 58f * dt);
            fuel = Mathf.Max(0f, fuel - (.14f + (speed / speedLimit + Mathf.Abs(lift)) * .35f) * dt);

            if (damage.action.WasPressedThisFrame())
                integrity = Mathf.Max(0f, integrity - 8f);
            if (nextObjective.action.WasPressedThisFrame() && ammunition > 0 && mission.RecordNextObjective())
                ammunition--;
            Publish();

            if (returnToBase.action.WasPressedThisFrame())
                mission.NotifyReturnToBase();
        }

        void Publish()
        {
            telemetry.PublishPose(new FlightPose(speed, altitude, heading, pitch, roll));
            telemetry.ReportFuel(fuel);
            telemetry.ReportIntegrity(integrity);
            telemetry.ReportAmmunition(ammunition);
        }

        void Enable(InputActionReference reference)
        {
            var action = reference.action;
            if (action.enabled)
                return;
            action.Enable();
            enabledHere.Add(action);
        }
    }
}
