// Importe les bibliothèques nécessaires
using System.Collections; // Pour les coroutines (IEnumerator)
using UnityEngine;         // Moteur de base de Unity
using UnityEngine.UI;      // Pour les composants UI comme RawImage
using TMPro;               // Pour les composants TextMeshPro

public class SensorReader : MonoBehaviour
{
    // --- VARIABLES PUBLIQUES ---
    // Ces variables apparaîtront comme des "cases" à remplir dans l'Inspector de Unity.
    public TMP_Text txtAccel, txtGyro, txtGPS, txtBattery, txtCam;
    public RawImage cameraPreview;

    // --- VARIABLES PRIVÉES ---
    private WebCamTexture camTex;
    private bool gyroEnabled;
    private Gyroscope gyro;

    void Start()
    {
        Application.targetFrameRate = 60;

        // Initialisation du Gyroscope
        gyroEnabled = SystemInfo.supportsGyroscope;
        if (gyroEnabled)
        {
            Input.gyro.enabled = true;
            gyro = Input.gyro;
        }

        // Initialisation de la Caméra
        if (WebCamTexture.devices.Length > 0)
        {
            camTex = new WebCamTexture();
            cameraPreview.texture = camTex;
            camTex.Play();
        }

        // Initialisation du GPS
        StartCoroutine(StartLocationService());
    }

    IEnumerator StartLocationService()
    {
        if (!Input.location.isEnabledByUser)
        {
            txtGPS.text = "GPS: désactivé par l'utilisateur";
            yield break;
        }

        Input.location.Start(1f, 0.5f);

        int maxWait = 20;
        while (Input.location.status == LocationServiceStatus.Initializing && maxWait > 0)
        {
            yield return new WaitForSeconds(1);
            maxWait--;
        }

        if (maxWait <= 0 || Input.location.status == LocationServiceStatus.Failed)
        {
            txtGPS.text = "GPS: Indisponible";
            yield break;
        }
    }

    void Update()
    {
        // Accéléromètre
        Vector3 a = Input.acceleration;
        txtAccel.text = $"Acc: {a.x:F2}, {a.y:F2}, {a.z:F2}";

        // Gyroscope
        if (gyroEnabled)
        {
            Vector3 g = gyro.rotationRateUnbiased;
            txtGyro.text = $"Gyro: {g.x:F2}, {g.y:F2}, {g.z:F2}";
        }
        else
        {
            txtGyro.text = "Gyro: non supporté";
        }

        // GPS
        if (Input.location.status == LocationServiceStatus.Running)
        {
            var data = Input.location.lastData;
            txtGPS.text = $"GPS: {data.latitude:F6}, {data.longitude:F6} | Acc: {data.horizontalAccuracy:F1}m";
        }

        // Batterie
        float bl = SystemInfo.batteryLevel;
        var bs = SystemInfo.batteryStatus;
        txtBattery.text = $"Batt: {(bl < 0 ? "?" : (bl * 100f).ToString("F0") + "%")} ({bs})";

        // Caméra
        if (camTex != null && camTex.isPlaying)
        {
            txtCam.text = $"Caméra: {camTex.width}x{camTex.height}";
        }
    }

    void OnDestroy()
    {
        if (camTex != null) camTex.Stop();
        Input.location.Stop();
    }
}