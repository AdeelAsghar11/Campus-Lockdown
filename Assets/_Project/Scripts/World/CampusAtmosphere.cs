using UnityEngine;
using UnityEngine.Rendering;

namespace CampusLockdown
{
    public class CampusAtmosphere : MonoBehaviour
    {
        public Color ambient = new Color(0.29f, 0.36f, 0.48f);
        public Color fogColor = new Color(0.09f, 0.13f, 0.21f);
        public float fogDensity = 0.015f;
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
