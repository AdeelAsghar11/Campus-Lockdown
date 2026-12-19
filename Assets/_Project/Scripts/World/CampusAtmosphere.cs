using UnityEngine;
using UnityEngine.Rendering;

namespace CampusLockdown
{
    public class CampusAtmosphere : MonoBehaviour
    {
        public Color ambient = new Color(0.34f, 0.39f, 0.49f);
        public Color fogColor = new Color(0.12f, 0.16f, 0.23f);
        public float fogDensity = 0.018f;
        public Material skybox;

        void OnEnable() => Apply();

        public void Apply()
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = ambient;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = fogColor;
            RenderSettings.fogDensity = fogDensity;
            if (skybox != null) RenderSettings.skybox = skybox;
        }
    }
}
