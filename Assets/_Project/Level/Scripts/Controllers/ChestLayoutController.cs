using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;
using UnityEngine;

namespace TreasureHunt.Level
{
    /// <summary>Fits the chest grid into LevelView.ChestArea and refits it when the area changes.</summary>
    internal sealed class ChestLayoutController : ControllerBase<LevelView>
    {
        /// <summary>World size a chest of scale 1 takes, with the gap to its neighbours.</summary>
        private static readonly Vector2 Cell = new(1.8f, 2f);

        /// <summary>So that tablets do not get giant chests.</summary>
        internal const float MaxScale = 1.25f;

        private readonly Vector3[] _corners = new Vector3[4];
        private Rect _fitted;

        public ChestLayoutController(IControllerFactory controllerFactory) : base(controllerFactory)
        {
        }

        protected override void OnStart()
        {
            Canvas.ForceUpdateCanvases();
            Refit();
            FollowAreaAsync(CancellationToken).Forget();
        }

        private async UniTaskVoid FollowAreaAsync(CancellationToken ct)
        {
            while (true)
            {
                await UniTask.Yield(PlayerLoopTiming.PreLateUpdate, ct);
                Refit();
            }
        }

        private void Refit()
        {
            Args.ChestArea.GetWorldCorners(_corners);
            var area = Rect.MinMaxRect(_corners[0].x, _corners[0].y, _corners[2].x, _corners[2].y);
            if (area == _fitted)
            {
                return;
            }
            _fitted = area;

            var count = Args.Chests.Count;
            var (columns, scale) = Fit(count, area.size);
            var rows = (count + columns - 1) / columns;
            for (var i = 0; i < count; i++)
            {
                var row = i / columns;
                // The last row may be shorter: it is centred too.
                var inRow = Mathf.Min(columns, count - row * columns);
                var x = (i % columns - (inRow - 1) / 2f) * Cell.x * scale;
                var y = ((rows - 1) / 2f - row) * Cell.y * scale;
                var chest = Args.Chests[i].transform;
                chest.position = new Vector3(area.center.x + x, area.center.y + y, 0f);
                chest.localScale = new Vector3(scale, scale, 1f);
            }
        }

        /// <summary>
        /// Of all column counts the one with the largest chests; on a tie the fuller grid, then the wider one.
        /// </summary>
        internal static (int columns, float scale) Fit(int count, Vector2 area)
        {
            var best = (columns: 1, scale: 0f);
            var bestEmpty = int.MaxValue;
            for (var columns = 1; columns <= count; columns++)
            {
                var rows = (count + columns - 1) / columns;
                var empty = columns * rows - count;
                var scale = Mathf.Min(area.x / (columns * Cell.x), area.y / (rows * Cell.y), MaxScale);
                if (scale < best.scale || (scale == best.scale && empty > bestEmpty))
                {
                    continue;
                }
                best = (columns, scale);
                bestEmpty = empty;
            }

            return best;
        }
    }
}
