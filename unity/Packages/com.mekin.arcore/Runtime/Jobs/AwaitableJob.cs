using System.Threading;
using Unity.Jobs;
using UnityEngine;

namespace Mekin.ArCore {
  public static partial class Job {
    public static async Awaitable WhenComplete(JobHandle job, CancellationToken cancellationToken = default) {
      while (!job.IsCompleted) {
        if (cancellationToken.IsCancellationRequested) {
          job.Complete();
          cancellationToken.ThrowIfCancellationRequested();
        }

        await Awaitable.NextFrameAsync(cancellationToken);
      }

      job.Complete();
    }
  }
}
