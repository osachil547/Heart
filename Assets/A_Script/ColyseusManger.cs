using Colyseus;
using UnityEngine;
using System.Threading.Tasks;
using System.Net;
using System.Security.Cryptography.X509Certificates;

public class ColyseusManager : MonoBehaviour
{
    private ColyseusClient client;
    private ColyseusRoom<NoState> room;

    private string serverAddress = "wss://211.60.148.237:2567";

    async void Start()
    {
        // SSL 인증서 오류 무시 (개발 중에만 사용, 배포 시에는 적절한 인증서 확인 필요)
        ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;

        await ConnectToServer();

        SendChat("안녕하세요, Colyseus!");
    }

    public async Task ConnectToServer()
    {
        Debug.Log("서버에 연결 시도 중...");

        int retryCount = 3;
        for (int i = 0; i < retryCount; i++)
        {
            try
            {
                client = new ColyseusClient(serverAddress);
                room = await client.JoinOrCreate<NoState>("my_room");
                Debug.Log($"서버 연결 성공! 룸 ID: {room.RoomId}, 세션 ID: {room.SessionId}");

                room.OnStateChange += (state, isFirst) =>
                {
                    Debug.Log("룸 상태 변경 감지");
                };

                room.OnMessage<string>("chat", (msg) =>
                {
                    Debug.Log($"받은 메시지: {msg}");
                });

                room.OnLeave += (code) =>
                {
                    Debug.Log($"룸 나감, 코드: {code}");
                };

                room.OnError += (code, message) =>
                {
                    Debug.LogError($"룸 에러 - 코드:{code}, 메시지:{message}");
                };
                return;
            }
            catch (System.Exception e)
            {
                Debug.LogError($"서버 연결 실패({i + 1}/{retryCount}): {e.Message}");
                await Task.Delay(2000); // 2초 후 재시도
            }
        }
        Debug.LogError("서버 연결 재시도 횟수 초과. 연결 실패.");
    }

    public void SendChat(string text)
    {
        if (room != null)
        {
            Task task = room.Send("chat", text);
            Debug.Log($"보낸 메시지: {text}");
        }
    }

    private async void OnApplicationQuit()
    {
        if (room != null)
        {
            await room.Leave();
            Debug.Log("서버 연결 종료");
        }
    }
}