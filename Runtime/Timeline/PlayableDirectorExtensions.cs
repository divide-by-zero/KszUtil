using System;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UniRx;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using Object = UnityEngine.Object;

namespace KszUtil
{
    public static class PlayableDirectorExtensions
    {
        // --- Observable ---
        public static IObservable<Unit> PlayAsObservable(this PlayableDirector self)
        {
            return Observable.Defer(() =>
            {
                self.Play();
                return self.WaitForFinishAsObservable();
            });
        }

        public static IObservable<Unit> PlayAsObservable(this PlayableDirector self, PlayableAsset playableAsset)
        {
            return Observable.Defer(() =>
            {
                self.Play(playableAsset);
                return self.WaitForFinishAsObservable();
            });
        }

        public static IObservable<Unit> PlayAsObservable(this PlayableDirector self, PlayableAsset playableAsset, DirectorWrapMode directorWrapMode)
        {
            return Observable.Defer(() =>
            {
                self.Play(playableAsset, directorWrapMode);
                return self.WaitForFinishAsObservable();
            });
        }

        public static IObservable<Unit> WaitForFinishAsObservable(this PlayableDirector self)
        {
            return WaitForFinishAsync(self).ToObservable().AsUnitObservable();
        }

        public static async UniTask PlayAsync(this PlayableDirector self, CancellationToken cancellationToken = default)
        {
            self.Play();
            await WaitForFinishAsync(self, cancellationToken);
        }

        public static async UniTask PlayAsync(this PlayableDirector self, PlayableAsset playableAsset, CancellationToken cancellationToken = default)
        {
            if (cancellationToken.IsCancellationRequested) return;
            self.Play(playableAsset);
            await WaitForFinishAsync(self, cancellationToken);
        }

        public static async UniTask PlayAsyncThrowIfCanceled(this PlayableDirector self, PlayableAsset playableAsset, DirectorWrapMode directorWrapMode, CancellationToken cancellationToken = default)
        {
            await self.PlayAsync(playableAsset, directorWrapMode, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
        }

        public static async UniTask PlayAsync(this PlayableDirector self, PlayableAsset playableAsset, DirectorWrapMode directorWrapMode, CancellationToken cancellationToken = default)
        {
            if (cancellationToken.IsCancellationRequested) return;
            self.Play(playableAsset, directorWrapMode);
            await WaitForFinishAsync(self, cancellationToken);
        }

        public static async UniTask WaitForFinishAsync(this PlayableDirector self, CancellationToken cancellationToken = default)
        {
            var ctr = cancellationToken.Register(() =>
            {
                if (self == default || self.extrapolationMode == DirectorWrapMode.Hold && IsFinished(self))
                    return;
                self.Stop();
            });

            using (ctr)
            {
                if (self.extrapolationMode == DirectorWrapMode.None)
                {
                    if (!self.playableGraph.IsValid())
                        self.RebuildGraph();
                    await self.playableGraph.WaitUntilDoneAsync(cancellationToken);
                }
                else
                {
                    while (!IsFinished(self))
                        await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken);
                }
            }
        }

        // --- AsyncEnumerable ---
        private static bool IsFinished(PlayableDirector playableDirector)
        {
            if (playableDirector == default) return true;

            switch (playableDirector.extrapolationMode)
            {
                case DirectorWrapMode.Hold:
                    return playableDirector.playableGraph.IsValid() &&
                           playableDirector.duration - playableDirector.time < double.Epsilon;
                case DirectorWrapMode.Loop:
                    return false;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public static async UniTask WaitUntilDoneAsync(this PlayableGraph self, CancellationToken cancellationToken = default)
        {
            while (self.IsValid() && !self.IsDone() && !cancellationToken.IsCancellationRequested)
            {
                await UniTask.Yield();
            }
        }
    }
}