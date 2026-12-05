using UnityEngine;

namespace Arcade.UI
{
    [CreateAssetMenu(menuName = "Arcade/Perfil de aeronave")]
    public sealed class AircraftProfile : ScriptableObject
    {
        [SerializeField] string displayName;
        [SerializeField] string menuName;
        [SerializeField] string description;
        [SerializeField] Sprite preview;
        [SerializeField, Range(0, 100)] int speed = 50;
        [SerializeField, Range(0, 100)] int handling = 50;
        [SerializeField, Range(0, 100)] int durability = 50;

        public string DisplayName => displayName;
        public string MenuName => string.IsNullOrWhiteSpace(menuName) ? displayName : menuName;
        public string Description => description;
        public Sprite Preview => preview;
        public int Speed => speed;
        public int Handling => handling;
        public int Durability => durability;
    }
}
