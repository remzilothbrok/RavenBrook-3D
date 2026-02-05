using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace DayNightSystem // Namespace ekledim, çakýþmalarý önler.
{
    public class DayNightController : MonoBehaviour
    {
        public Light directionalLight; // Güneþ ýþýðý
        public float dayDurationInSeconds = 100.0f; // Bir günün uzunluðu
        private float currentTimeOfDay = 0.0f; // Gün içindeki zaman [0,1] arasýnda
        public int currentHour; // Günün saati

        public List<SkyboxTimeMapping> timeMappings; // Skybox'lar için zaman ayarlarý

        public List<Renderer> emissiveObjects; // Emissive efekt uygulanacak nesneler
        public Color emissiveColor = Color.white; // Iþýðýn rengi
        public float emissiveIntensity = 1.0f; // Iþýðýn þiddeti

        public GameObject streetLights; // Sokak lambalarýný içeren obje

        private float blendedValue = 0.0f;

        void Update()
        {
            // Gün içindeki zamaný hesapla
            currentTimeOfDay += Time.deltaTime / dayDurationInSeconds;
            currentTimeOfDay %= 1; // 0 ile 1 arasýnda döngü
            currentHour = Mathf.FloorToInt(currentTimeOfDay * 100); // Saat formatý için

            // Directional light yönünü güncelle
            directionalLight.transform.rotation = Quaternion.Euler(new Vector3(currentTimeOfDay * 360, 170, 0));

            // Skybox'ý güncelle
            UpdateSkybox();

            // Gece mi gündüz mü kontrol et
            bool isNight = currentHour >= 19 || currentHour < 6; // Gece: 19:00 - 06:00
            UpdateEmissiveObjects(isNight); // Materyalleri güncelle
            UpdateStreetLights(isNight); // Sokak lambalarýný güncelle
        }

        private void UpdateSkybox()
        {
            Material currentSkybox = null;

            foreach (SkyboxTimeMapping mapping in timeMappings)
            {
                if (currentHour == mapping.hour)
                {
                    currentSkybox = mapping.skyboxMaterial;

                    if (currentSkybox.shader.name == "Custom/SkyboxTransition")
                    {
                        blendedValue += Time.deltaTime / (dayDurationInSeconds / 100);
                        blendedValue = Mathf.Clamp01(blendedValue);

                        currentSkybox.SetFloat("_TransitionFactor", blendedValue / 30);
                    }
                    else
                    {
                        blendedValue = 0;
                    }
                }
            }

            if (currentSkybox != null)
            {
                RenderSettings.skybox = currentSkybox;
            }
        }

        private void UpdateEmissiveObjects(bool isNight)
        {
            foreach (Renderer renderer in emissiveObjects)
            {
                if (renderer != null && renderer.material != null)
                {
                    if (isNight)
                    {
                        renderer.material.EnableKeyword("_EMISSION");
                        renderer.material.SetColor("_EmissionColor", emissiveColor * emissiveIntensity);
                    }
                    else
                    {
                        renderer.material.DisableKeyword("_EMISSION");
                        renderer.material.SetColor("_EmissionColor", Color.black);
                    }
                }
            }
        }

        private void UpdateStreetLights(bool isNight)
        {
            if (streetLights == null) return;

            // Sokak lambalarýnýn ýþýk bileþenlerini al
            Light[] lights = streetLights.GetComponentsInChildren<Light>();

            foreach (Light light in lights)
            {
                light.enabled = isNight; // Gece ýþýklarý aç, gündüz kapat
            }
        }

        [System.Serializable]
        public class SkyboxTimeMapping
        {
            public string phaseName;
            public int hour;
            public Material skyboxMaterial;
        }
    }
}
