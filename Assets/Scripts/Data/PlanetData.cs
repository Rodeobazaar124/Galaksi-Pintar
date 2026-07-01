using UnityEngine;

namespace SolarSystem.Data
{
    [CreateAssetMenu(fileName = "NewPlanetData", menuName = "Solar System/Planet Data", order = 1)]
    public class PlanetData : ScriptableObject
    {
        [Header("General Info")]
        public string planetName;
        
        [TextArea(2, 5)]
        public string description;

        [Header("Statistics")]
        [Tooltip("Jarak dari Matahari (contoh: '57,9 Juta Km' atau '0,39 SA')")]
        public string distanceFromSun;

        [Tooltip("Diameter planet (contoh: '4.879 Km')")]
        public string diameter;

        [Tooltip("Jumlah satelit alami / bulan")]
        public int moonsCount;

        [Header("Educational Details")]
        [TextArea(3, 10)]
        public string[] funFacts;

        [Header("Visual & Audio Assets")]
        public Sprite planetSprite;
        public AudioClip narrationClip;
    }
}
