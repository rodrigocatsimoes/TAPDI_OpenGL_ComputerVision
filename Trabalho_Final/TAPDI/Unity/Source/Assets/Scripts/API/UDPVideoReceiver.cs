using UnityEngine;
using UnityEngine.UI;
using System.Net;
using System.Net.Sockets;
using System.Threading;

public class UDPVideoReceiver : MonoBehaviour
{
    [Header("UDP Settings")]
    public int port = 5066;
    public RawImage targetImage;
    
    private UdpClient client;
    private Thread receiveThread;
    private bool isRunning = false;
    
    private byte[] receivedData = null;
    private bool hasNewData = false;
    private object dataLock = new object();

    private Texture2D texture;

    void Awake()
    {
        texture = new Texture2D(2, 2);
    }

    void OnEnable()
    {
        if (targetImage != null)
        {
            targetImage.texture = texture;
        }

        if (isRunning) return;

        isRunning = true;
        receiveThread = new Thread(new ThreadStart(ReceiveData));
        receiveThread.IsBackground = true;
        receiveThread.Start();
        Debug.Log($"UDP Video Receiver started on port {port}");
    }

    void OnDisable()
    {
        StopReceiver();
    }

    private void StopReceiver()
    {
        isRunning = false;
        if (client != null)
        {
            try { client.Close(); } catch {}
            client = null;
        }
        if (receiveThread != null && receiveThread.IsAlive)
        {
            receiveThread.Abort(); 
        }
    }

    private void ReceiveData()
    {
        try
        {
            client = new UdpClient();
            client.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            client.Client.ReceiveBufferSize = 1024 * 1024;
            client.Client.Bind(new IPEndPoint(IPAddress.Any, port));
            
            IPEndPoint anyIP = new IPEndPoint(IPAddress.Any, 0);

            while (isRunning)
            {
                try 
                {
                    byte[] data = client.Receive(ref anyIP);
                    
                    if (data.Length > 0)
                    {
                        lock (dataLock)
                        {
                            receivedData = data;
                            hasNewData = true;
                        }
                    }
                }
                catch (SocketException) { break; }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("UDP Video Error: " + e.Message);
        }
        finally
        {
            if (client != null) client.Close();
        }
    }

    void Update()
    {
        if (hasNewData)
        {
            byte[] dataToProcess = null;
            lock (dataLock)
            {
                dataToProcess = receivedData;
                hasNewData = false;
            }

            if (dataToProcess != null && dataToProcess.Length > 0)
            {
                try
                {
                    texture.LoadImage(dataToProcess); 
                }
                catch {}
            }
        }
    }

    void OnDestroy()
    {
        StopReceiver();
    }
}