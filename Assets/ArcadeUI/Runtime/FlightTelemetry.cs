using UnityEngine;

namespace Arcade.UI
{
    public readonly struct FlightPose
    {
        public readonly float Speed;
        public readonly float Altitude;
        public readonly float Heading;
        public readonly float Pitch;
        public readonly float Roll;

        public FlightPose(float speed, float altitude, float heading, float pitch, float roll)
        {
            Speed = Mathf.Max(0f, speed);
            Altitude = altitude;
            Heading = Mathf.Repeat(heading, 360f);
            Pitch = pitch;
            Roll = roll;
        }
    }

    public sealed class FlightTelemetry : MonoBehaviour
    {
        [SerializeField] Rigidbody aircraft;
        [SerializeField, Tooltip("Origen de altitud en metros.")] Transform altitudeReference;
        FlightPose? publishedPose;

        public float? Fuel { get; private set; }
        public float? Integrity { get; private set; }
        public int? Ammunition { get; private set; }

        public FlightPose? ReadPose()
        {
            if (aircraft == null)
                return publishedPose;
            if (!aircraft.gameObject.activeInHierarchy)
                return null;

            Quaternion orientation = aircraft.rotation;
            Vector3 forward = orientation * Vector3.forward;
            Vector3 right = orientation * Vector3.right;
            Vector3 horizontalForward = Vector3.ProjectOnPlane(forward, Vector3.up);
            if (horizontalForward.sqrMagnitude < .0001f)
                horizontalForward = Vector3.Cross(right, Vector3.up);
            float heading = Vector3.SignedAngle(Vector3.forward, horizontalForward, Vector3.up);
            float pitch = Mathf.Asin(Mathf.Clamp(forward.y, -1f, 1f)) * Mathf.Rad2Deg;
            Vector3 levelRight = Vector3.Cross(Vector3.up, horizontalForward);
            float roll = -Vector3.SignedAngle(levelRight, right, forward);
            float datum = altitudeReference != null ? altitudeReference.position.y : 0f;
            return new FlightPose(aircraft.linearVelocity.magnitude * 3.6f, aircraft.position.y - datum,
                heading, pitch, roll);
        }

        public void BindAircraft(Rigidbody body)
        {
            aircraft = body;
            publishedPose = null;
        }

        public void PublishPose(FlightPose pose) => publishedPose = pose;
        public void ReportFuel(float percent) => Fuel = Mathf.Clamp(percent, 0f, 100f);
        public void ReportIntegrity(float percent) => Integrity = Mathf.Clamp(percent, 0f, 100f);
        public void ReportAmmunition(int rounds) => Ammunition = Mathf.Max(0, rounds);
    }
}
