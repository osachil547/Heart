using Colyseus;
using UnityEngine;
using System.Threading.Tasks;

public class ColyseusManager : MonoBehaviour
{
    private ColyseusClient client;
    private ColyseusRoom<NoState> room;

    private string serverAddress = "ws://localhost:2567";

    async void Start()
    {
        await ConnectToServer();

        SendChat("안녕하세요, Colyseus!");
    }

    public async Task ConnectToServer()
    {
        Debug.Log("서버에 연결 시도 중...");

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
        }
        catch (System.Exception e)
        {
            Debug.LogError($"서버 연결 실패: {e.Message}");
        }
    }

    public void SendChat(string text)
    {
        if (room != null)
        {
            room.Send("chat", text);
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