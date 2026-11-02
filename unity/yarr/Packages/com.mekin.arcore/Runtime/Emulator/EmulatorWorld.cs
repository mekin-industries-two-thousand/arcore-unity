using System;
using System.Collections.Generic;
using UnityEngine;

namespace Mekin.ArCore {
  partial class Emulator {
    public class World {
      int _frame;
      
      readonly Dictionary<int, List<Action<World>>> _events = new();
      
      public readonly List<Trackable> Trackables = new();
      
      public readonly List<Anchor> Anchors = new();

      public void EnqueueEvent(int frame, Action<World> action) {
        if (!_events.TryGetValue(frame, out var queue)) {
          queue = new();
          _events.Add(frame, queue);
        }
        
        queue.Add(action);
      }

      public void Update() {
        if (_events.TryGetValue(_frame, out var queue)) {
          foreach (var action in queue) {
            try {
              action(this);
            } catch (Exception e) {
              Debug.LogException(e);
            }
          }
        }

        _frame++;
      }
    }
  }
}
