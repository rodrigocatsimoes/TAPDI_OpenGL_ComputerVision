using UnityEngine;
using System;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;

public class OpenPoseReceiver : MonoBehaviour
{
    [Header("Network Settings")]
    public int port = 5065;

    [Header("Body Settings")]
    public Transform[] bodyJoints;

    [Header("Scale and Position")]
    public float scaleFactor = 0.01f; 
    public bool invertX = false;      
    public bool invertY = true;       
    public Vector3 offset = Vector3.zero; 

    [Header("Smoothing")]
    [Range(0.01f, 1f)]
    public float lerpSpeed = 0.3f; 

    private Thread receiveThread;
    private UdpClient client;
    private bool isRunning = true;

    private Vector3[] targetPositions; 
    private bool[] activeJoints;       
    private object dataLock = new object(); 

    [Serializable]
    public class BodyData
    {
        public float[] keypoints; 
    }

    void Start()
    {
        int size = bodyJoints.Length;
        targetPositions = new Vector3[size];
        activeJoints = new bool[size];

        receiveThread = new Thread(new ThreadStart(ReceiveData));
        receiveThread.IsBackground = true;
        receiveThread.Start();

        Debug.Log("UDP Receiver started on port " + port);
    }

    private void ReceiveData()
    {
        client = new UdpClient();
        client.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        client.Client.Bind(new IPEndPoint(IPAddress.Any, port));
        
        // Timeout para nao bloquear para sempre ao sair
        client.Client.ReceiveTimeout = 500; 

        IPEndPoint anyIP = new IPEndPoint(IPAddress.Any, 0);

        while (isRunning)
        {
            try
            {
                byte[] data = client.Receive(ref anyIP);
                string text = Encoding.UTF8.GetString(data);

                BodyData pose = JsonUtility.FromJson<BodyData>(text);

                if (pose != null && pose.keypoints != null)
                {
                    lock (dataLock) 
                    {
                        ParseKeypoints(pose.keypoints);
                    }
                }
            }
            catch (SocketException) 
            {
                // Timeout ou Socket Fechado - normal, continua o loop para checar isRunning
            }
            catch (Exception err)
            {
                if (isRunning) Debug.LogWarning("UDP Error: " + err.Message);
            }
        }
    }

    void OnDisable()
    {
        isRunning = false;
        if (client != null) client.Close();
        if (receiveThread != null && receiveThread.IsAlive) 
        {
            receiveThread.Join(100); // Espera 100ms para morrer simpaticamente
            if (receiveThread.IsAlive) receiveThread.Abort(); // Senao, mata
        }
    }

    void ParseKeypoints(float[] raw)
    {
        int index = 0;
        for (int i = 0; i < raw.Length; i += 3)
        {
            if (index >= targetPositions.Length) break;

            float x = raw[i];
            float y = raw[i + 1];
            float score = raw[i + 2];

            if (score > 0.1f && (x != 0 || y != 0)) 
            {
                float xPos = (x - 640) * scaleFactor;
                float yPos = (y - 360) * scaleFactor;

                if (invertX) xPos = -xPos; 
                if (invertY) yPos = -yPos;

                targetPositions[index] = new Vector3(xPos, yPos, 0) + offset;
                activeJoints[index] = true;
            }
            else
            {
                activeJoints[index] = false;
            }
            index++;
        }
    }

    void Update()
    {
        lock (dataLock) 
        {
            for (int i = 0; i < bodyJoints.Length; i++)
            {
                if (bodyJoints[i] != null && activeJoints[i])
                {
                    bodyJoints[i].localPosition = Vector3.Lerp(
                        bodyJoints[i].localPosition,
                        targetPositions[i],
                        lerpSpeed 
                    );
                }
            }
        }
    }
}