using Client;
using UnityEngine;

public class Main : MonoBehaviour
{
    [SerializeField] Ui _ui;

    void Awake()
    {
        var server = new Server.Server();
        var client = new Client.Client(server.entry);

        _ui.Init(client);
    }
}
