using System;
using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEditor;
using UnityEditor.Networking.PlayerConnection;
using UnityEngine;
using UnityEngine.Networking.PlayerConnection;
using Debug = UnityEngine.Debug;

namespace Mekin.ArCore.Editor {
  public class EditorRemoteTest : ScriptableObject {
    string _bundleId;
    int _hostPort = 54321;
    CancellationTokenSource _cts;
    TcpClient _client;
    NetworkMessenger _messenger;

    void OnPlayerConnected(int playerId) {
      Debug.Log($"Player {playerId} connected.");
    }

    void OnConnectionInfo(MessageEventArgs args) {
      if (!string.IsNullOrEmpty(_bundleId)) return;

      var connectionInfo = Encoding.UTF8.GetString(args.data);
      Debug.Log($"Connection info: {connectionInfo}");
      var parts = connectionInfo.Split(':');

      if (parts.Length < 2) {
        Debug.LogError($"Invalid connection string format: {connectionInfo}");
        return;
      }

      var bundleId = parts[0];
      var targetPort = int.Parse(parts[1]);
      var endPoint = new IPEndPoint(IPAddress.Loopback, _hostPort);

      var result = Adb.ExeCommand($"forward tcp:{_hostPort} tcp:{targetPort}");

      if (result.ExitCode == 0) {
        _bundleId = bundleId;
        Debug.Log($"Established adb tunnel via port {targetPort}");

        _cts = new CancellationTokenSource();
        _ = StartConnectionAsync(endPoint, _cts.Token);
      } else {
        Debug.Log($"Failed to create adb tunnel on port {targetPort}: {result.StdErr}");
      }
    }

    public async Task TestRoundtripTime() {
      var stopwatch = new Stopwatch();
      while (!_cts.IsCancellationRequested) {
        if (_messenger != null) {
          Debug.Log("Start roundtrip test");
          stopwatch.Restart();
          _messenger.SendMessage(PlayerRemoteTest.MessageId.Ping, null);
          using var response = _messenger.WaitForMessage(PlayerRemoteTest.MessageId.Ping);
          Debug.Log($"Roundtrip took {stopwatch.Elapsed.TotalMilliseconds} ms");
        }

        await Task.Delay(TimeSpan.FromSeconds(1), cancellationToken: _cts.Token);
      }
    }

    public async Task StartConnectionAsync(IPEndPoint endPoint, CancellationToken cancellationToken) {
      _client = new TcpClient {
        NoDelay = true
      };

      Debug.Log($"Connecting to {endPoint}");
      await _client.ConnectAsync(endPoint.Address, endPoint.Port);
      Debug.Log($"Connected to {endPoint}");

      _messenger = new NetworkMessenger(_client.GetStream(), _cts.Token);

      // Send some test data
      _ = Task.Run(TestRoundtripTime, _cts.Token);
    }

    public void OnEnable() {
      Debug.Log($"Listening for player connection ...");
      EditorConnection.instance.RegisterConnection(OnPlayerConnected);
      EditorConnection.instance.Register(PlayerRemoteTest.MessageId.ConnectionInfo, OnConnectionInfo);
    }

    public void OnDisable() {
      _cts?.Cancel();

      _client?.Dispose();
      _messenger?.DisposeAsync();

      _client = null;
      _messenger = null;

      EditorConnection.instance.UnregisterConnection(OnPlayerConnected);
      EditorConnection.instance.Unregister(PlayerRemoteTest.MessageId.ConnectionInfo, OnConnectionInfo);
    }

    [MenuItem("Mekin/Remote")]
    static void StartRemote() {
      var test = CreateInstance<EditorRemoteTest>();
      test.hideFlags = HideFlags.HideAndDontSave;
    }
  }
}
