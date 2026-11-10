using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Mekin.ArCore {
  partial class WorldEmulator {
    public class World {
      public readonly struct Atter {
        readonly int _frame;
        readonly World _world;

        internal Atter(int frame, World world) {
          _frame = frame;
          _world = world;
        }

        public void AddTrackable(Trackable trackable) => PerformAction(world => world.Trackables.Add(trackable));

        public void AddAnchor(Anchor anchor) => PerformAction(world => world.Anchors.Add(anchor));

        public void PerformAction(Action<World> action) {
          _world.EnqueueAction(_frame, action);
        }
      }
      
      int _frame;
      
      readonly Dictionary<int, List<Action<World>>> _events = new();

      static T PtrAs<T>(IntPtr ptr) where T : class {
        if (ptr == IntPtr.Zero) return null;
        var handle = GCHandle.FromIntPtr(ptr);
        if (!handle.IsAllocated) return null;
        return handle.Target as T;
      }
      
      public Trackable GetTrackable(IntPtr ptr) => PtrAs<Trackable>(ptr);

      public readonly HashSet<Trackable> Trackables = new();

      public readonly HashSet<Anchor> Anchors = new();

      public void EnqueueAction(int frame, Action<World> action) {
        if (!_events.TryGetValue(frame, out var queue)) {
          queue = new();
          _events.Add(frame, queue);
        }

        queue.Add(action);
      }

      public Atter At(int frame) => new(_frame, this);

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
