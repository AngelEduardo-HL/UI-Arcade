using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Arcade.UI
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class InstrumentFace : MaskableGraphic
    {
        enum Display { Dial, Horizon, Reticle }
        [SerializeField] Display display;
        [SerializeField] Color32 plate = new(247, 250, 250, 255);
        [SerializeField] Color32 ink = new(63, 90, 103, 255);
        [SerializeField] Color32 edge = new(117, 139, 149, 255);
        [SerializeField] Color32 sky = new(199, 221, 230, 255);
        [SerializeField] Color32 ground = new(215, 202, 180, 255);

        const int Segments = 64;
        readonly List<Vector2> clipped = new(Segments + 2);
        bool hasReading;
        float value;
        float pitch;
        float roll;

        public void SetScale(float fraction)
        {
            fraction = Mathf.Clamp01(fraction);
            if (hasReading && Mathf.Approximately(value, fraction))
                return;
            hasReading = true;
            value = fraction;
            SetVerticesDirty();
        }

        public void SetAttitude(float nose, float bank)
        {
            if (hasReading && Mathf.Approximately(pitch, nose) && Mathf.Approximately(roll, bank))
                return;
            hasReading = true;
            pitch = nose;
            roll = bank;
            SetVerticesDirty();
        }

        public void ClearReading()
        {
            if (!hasReading)
                return;
            hasReading = false;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect rect = GetPixelAdjustedRect();
            Vector2 center = rect.center;
            float radius = Mathf.Min(rect.width, rect.height) * .5f - 1f;
            if (radius < 2f)
                return;

            if (display == Display.Reticle)
            {
                DrawReticle(mesh, center, radius);
                return;
            }

            Circle(mesh, center, radius, 0f, edge);
            Circle(mesh, center, radius - 2f, 0f, plate);
            if (display == Display.Horizon)
                DrawHorizon(mesh, center, radius * .82f);
            else
                DrawDial(mesh, center, radius);
        }

        void DrawDial(VertexHelper mesh, Vector2 center, float radius)
        {
            for (int tick = 0; tick <= 8; tick++)
            {
                Vector2 direction = Direction(Mathf.Lerp(-136f, 136f, tick / 8f));
                float inside = tick % 2 == 0 ? .70f : .78f;
                Line(mesh, center + direction * (radius * inside), center + direction * (radius * .88f), 1.8f, edge);
            }
            if (!hasReading)
                return;
            Vector2 tip = center + Direction(Mathf.Lerp(-136f, 136f, value)) * (radius * .72f);
            Line(mesh, center, tip, 2.8f, ink);
            Circle(mesh, center, radius * .085f, 0f, ink);
        }

        void DrawHorizon(VertexHelper mesh, Vector2 center, float radius)
        {
            if (!hasReading)
                return;
            Circle(mesh, center, radius, 0f, sky);
            Vector2 normal = Direction(-roll);
            float height = Mathf.Clamp(-pitch / 45f, -.88f, .88f) * radius;
            clipped.Clear();
            Vector2 previous = Direction(0f) * radius;
            float previousDistance = Vector2.Dot(previous, normal) - height;
            for (int i = 1; i <= Segments; i++)
            {
                Vector2 point = Direction(i * (360f / Segments)) * radius;
                float distance = Vector2.Dot(point, normal) - height;
                if ((previousDistance <= 0f) != (distance <= 0f))
                    clipped.Add(Vector2.LerpUnclamped(previous, point, previousDistance / (previousDistance - distance)));
                if (distance <= 0f)
                    clipped.Add(point);
                previous = point;
                previousDistance = distance;
            }

            for (int i = 1; i < clipped.Count - 1; i++)
                Triangle(mesh, center + clipped[0], center + clipped[i], center + clipped[i + 1], ground);

            Vector2 along = new(normal.y, -normal.x);
            float span = Mathf.Sqrt(radius * radius - height * height) * .98f;
            Vector2 middle = center + normal * height;
            Line(mesh, middle - along * span, middle + along * span, 1.8f, edge);
            Line(mesh, center + new Vector2(-radius * .28f, 5f), center + Vector2.down * 2f, 2.4f, ink);
            Line(mesh, center + Vector2.down * 2f, center + new Vector2(radius * .28f, 5f), 2.4f, ink);
            Line(mesh, center + new Vector2(-radius * .48f, -11f), center + new Vector2(radius * .48f, -11f), 2.2f, ink);
        }

        void DrawReticle(VertexHelper mesh, Vector2 center, float radius)
        {
            Circle(mesh, center, radius * .48f, radius * .48f - 1.3f, ink);
            for (int i = 0; i < 4; i++)
            {
                Vector2 axis = Direction(i * 90f);
                Line(mesh, center + axis * (radius * .60f), center + axis * (radius * .98f), 1.3f, ink);
            }
        }

        static Vector2 Direction(float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            return new Vector2(Mathf.Sin(radians), Mathf.Cos(radians));
        }

        static void Circle(VertexHelper mesh, Vector2 center, float radius, float inner, Color32 tint)
        {
            for (int i = 0; i < Segments; i++)
            {
                Vector2 a = Direction(i * (360f / Segments));
                Vector2 b = Direction((i + 1) * (360f / Segments));
                if (inner <= 0f)
                    Triangle(mesh, center, center + a * radius, center + b * radius, tint);
                else
                    Quad(mesh, center + a * inner, center + a * radius, center + b * radius, center + b * inner, tint);
            }
        }

        static void Line(VertexHelper mesh, Vector2 start, Vector2 end, float width, Color32 tint)
        {
            Vector2 axis = (end - start).normalized;
            Vector2 side = new Vector2(-axis.y, axis.x) * (width * .5f);
            Quad(mesh, start + side, end + side, end - side, start - side, tint);
        }

        static void Triangle(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c, Color32 tint)
        {
            int index = mesh.currentVertCount;
            mesh.AddVert(a, tint, Vector2.zero);
            mesh.AddVert(b, tint, Vector2.zero);
            mesh.AddVert(c, tint, Vector2.zero);
            mesh.AddTriangle(index, index + 1, index + 2);
        }

        static void Quad(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color32 tint)
        {
            int index = mesh.currentVertCount;
            mesh.AddVert(a, tint, Vector2.zero);
            mesh.AddVert(b, tint, Vector2.zero);
            mesh.AddVert(c, tint, Vector2.zero);
            mesh.AddVert(d, tint, Vector2.zero);
            mesh.AddTriangle(index, index + 1, index + 2);
            mesh.AddTriangle(index, index + 2, index + 3);
        }
    }
}
