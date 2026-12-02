using System;
using System.IO.Ports;
using System.Threading;
using UnityEngine;

public class VRLampSerialController : MonoBehaviour
{
    [Header("Serial 設定")]
    public string portName = "COM3";
    public int baudRate = 115200;

    [Header("UI 控制器參考")]
    public LampUIController uiController;

    [Header("VR 檯燈物件 (依序對應：0=紅, 1=綠, 2=藍)")]
    public Light[] lampLights = new Light[3];
    public Renderer[] lampBulbs = new Renderer[3];

    [Header("三盞燈獨立顏色與亮度參數")]
    public Color[] lampColors = new Color[3] { Color.red, Color.green, Color.blue };
    public float maxLightIntensity = 5.0f;

    private SerialPort serialPort;
    private Thread readThread;
    private volatile bool isRunning = false;
    private volatile int latestPotValue = 0;

    private float[] lampBrightness = new float[3] { 0f, 0f, 0f };
    private int[] lastSentPwm = new int[3] { -1, -1, -1 };

    void Start()
    {
        for (int i = 0; i < 3; i++)
        {
            if (lampLights[i] != null)
            {
                lampLights[i].color = lampColors[i];
            }
            if (lampBulbs[i] != null)
            {
                lampBulbs[i].material.color = lampColors[i] * 0.3f;
            }
        }

        OpenSerialPort();
    }

    void OpenSerialPort()
    {
        try
        {
            serialPort = new SerialPort(portName, baudRate);
            serialPort.ReadTimeout = 100;
            serialPort.Open();
            isRunning = true;

            readThread = new Thread(ReadSerialLoop);
            readThread.IsBackground = true;
            readThread.Start();
            Debug.Log($"[Serial] 成功連線至 {portName}");
        }
        catch (Exception e)
        {
            Debug.LogError($"[Serial] 無法開啟 {portName}: {e.Message}");
        }
    }

    void ReadSerialLoop()
    {
        while (isRunning && serialPort != null && serialPort.IsOpen)
        {
            try
            {
                string line = serialPort.ReadLine().Trim();
                if (line.StartsWith("POT:"))
                {
                    if (int.TryParse(line.Substring(4), out int val))
                    {
                        latestPotValue = Mathf.Clamp(val, 0, 1023);
                    }
                }
            }
            catch (TimeoutException) { }
            catch (Exception) { }
        }
    }

    void Update()
    {
        float normalizedPot = latestPotValue / 1023f;

        // 從 UIController 讀取目前選中的目標 (Red->0, Green->1, Blue->2, None->-1)
        int activeLampIndex = uiController != null ? ((int)uiController.CurrentTarget) - 1 : -1;
        if (activeLampIndex >= 0 && activeLampIndex < 3)
        {
            lampBrightness[activeLampIndex] = normalizedPot;
        }

        bool needSendToArduino = false;
        int[] currentPwm = new int[3];

        for (int i = 0; i < 3; i++)
        {
            if (lampLights[i] != null)
            {
                lampLights[i].intensity = lampBrightness[i] * maxLightIntensity;
            }
            if (lampBulbs[i] != null)
            {
                lampBulbs[i].material.EnableKeyword("_EMISSION");
                lampBulbs[i].material.SetColor("_EmissionColor", lampColors[i] * (lampBrightness[i] * 2.5f));
            }

            currentPwm[i] = Mathf.RoundToInt(lampBrightness[i] * 255f);
            if (currentPwm[i] != lastSentPwm[i])
            {
                needSendToArduino = true;
            }
        }

        if (needSendToArduino && serialPort != null && serialPort.IsOpen)
        {
            string msg = $"LED:{currentPwm[0]},{currentPwm[1]},{currentPwm[2]}\n";
            try
            {
                serialPort.Write(msg);
                Array.Copy(currentPwm, lastSentPwm, 3);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[Serial] 寫入失敗: {e.Message}");
            }
        }
    }

    void OnDestroy()
    {
        isRunning = false;
        if (serialPort != null && serialPort.IsOpen)
        {
            try { serialPort.Write("LED:0,0,0\n"); } catch { }
            serialPort.Close();
        }
        if (readThread != null && readThread.IsAlive)
        {
            readThread.Join(200);
        }
    }
}