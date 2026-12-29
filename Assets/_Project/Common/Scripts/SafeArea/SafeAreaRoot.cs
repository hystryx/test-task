#nullable enable
using System.Collections.Generic;
using UnityEngine;

namespace TreasureHunt.Common
{
    [ExecuteAlways]
    [RequireComponent(typeof(RectTransform))]
    [DisallowMultipleComponent]
    public class SafeAreaRoot : MonoBehaviour
    {
        private const DrivenTransformProperties DrivenProperties =
            DrivenTransformProperties.Anchors | DrivenTransformProperties.AnchoredPosition | DrivenTransformProperties.SizeDelta;

        internal static readonly Color OutlineColor = new(0.2f, 0.9f, 0.4f);
        internal static readonly Color BannerColor = new(1f, 0.6f, 0.1f, 0.35f);
        internal static readonly Color InsetColor = new(1f, 0.3f, 0.3f, 0.25f);

        internal static readonly HashSet<SafeAreaRoot> Active = new();

        [SerializeField, Tooltip("Which safe-area edges this root takes.")]
        private SafeAreaEdges _adjustEdges = SafeAreaEdges.All;

        [SerializeField, Tooltip("Keep this root clear of the banner strip at the bottom of the screen. Off keeps today's behaviour: the root is the plain safe area.")]
        private bool _keepClearOfBanner;

        [SerializeField, Tooltip("Draw the root, the banner strip and the safe-area insets in the Scene view, and in the Game view while its Gizmos button is on.")]
        private bool _drawGizmos = true;

        private DrivenRectTransformTracker _tracker;
        private RectTransform _rectTransform = null!;
        private Canvas? _canvas;
        private bool _tracking;
        private float _bannerHeightUnits;

        internal Canvas? Canvas => _canvas != null ? _canvas : _canvas = GetComponentInParent<Canvas>();

        private static SafeAreaRoot? Above(Transform transform)
        {
            var parent = transform.parent;
            return parent != null ? parent.GetComponentInParent<SafeAreaRoot>(true) : null;
        }

        private void Awake()
        {
            _rectTransform = (RectTransform)transform;
            if (Application.isPlaying && !LeavesRectAlone(gameObject)) ReportAuthoringMistakes();
        }

        private void OnEnable()
        {
            _rectTransform = (RectTransform)transform;
            if (LeavesRectAlone(gameObject)) return;

            _tracker.Add(this, _rectTransform, DrivenProperties);
            _tracking = true;
            if (Application.isPlaying) Active.Add(this);
            Apply();
        }

        private void OnDisable()
        {
            Active.Remove(this);
            if (!_tracking) return;

            ResetToFullStretch();
            _tracker.Clear();
            _tracking = false;
        }

        private void Update()
        {
            if (!_tracking) return;
            Apply();
        }

        private void OnTransformParentChanged()
        {
            _canvas = null;
        }

        private void OnCanvasHierarchyChanged()
        {
            _canvas = null;
        }

        private void Apply()
        {
            var layout = SafeArea.For(Canvas, _adjustEdges, _keepClearOfBanner);
            _bannerHeightUnits = _keepClearOfBanner ? layout.BannerHeightUnits : 0f;

            if (IsApplied(layout.Anchors)) return;

            SetRect(layout.Anchors.Min, layout.Anchors.Max);
        }

        private bool IsApplied(SafeAreaAnchors anchors)
        {
            return _rectTransform.anchorMin == anchors.Min
                   && _rectTransform.anchorMax == anchors.Max
                   && _rectTransform.anchoredPosition == Vector2.zero
                   && _rectTransform.sizeDelta == Vector2.zero;
        }

        private void ResetToFullStretch()
        {
            SetRect(Vector2.zero, Vector2.one);
        }

        private void SetRect(Vector2 anchorMin, Vector2 anchorMax)
        {
            _rectTransform.anchorMin = anchorMin;
            _rectTransform.anchorMax = anchorMax;
            _rectTransform.anchoredPosition = Vector2.zero;
            _rectTransform.sizeDelta = Vector2.zero;
        }

        private static bool LeavesRectAlone(GameObject gameObject)
        {
#if UNITY_EDITOR
            if (!UnityEditor.SceneManagement.EditorSceneManager.IsPreviewScene(gameObject.scene)) return false;
            return UnityEditor.SceneManagement.PrefabStageUtility.GetPrefabStage(gameObject) == null;
#else
            return false;
#endif
        }

        private void ReportAuthoringMistakes()
        {
            if (Above(_rectTransform) != null)
            {
                Debug.LogError($"{nameof(SafeAreaRoot)} on '{name}' is nested inside another {nameof(SafeAreaRoot)}, the inner one would take a fraction of an already shrunk rect.", this);
            }

            var canvas = GetComponentInParent<Canvas>();
            if (canvas == null)
            {
                Debug.LogError($"{nameof(SafeAreaRoot)} on '{name}' has no Canvas above it. The safe area is applied as a fraction of the canvas rect.", this);
                return;
            }

            ReportCanvasThatDoesNotCoverTheScreen(canvas.rootCanvas);

            for (var ancestor = _rectTransform.parent as RectTransform; ancestor != null && ancestor != canvas.rootCanvas.transform; ancestor = ancestor.parent as RectTransform)
            {
                if (IsFullStretch(ancestor)) continue;

                Debug.LogError($"{nameof(SafeAreaRoot)} on '{name}' sits under '{ancestor.name}', which is not a full-stretch rect, so the inset would be a fraction of that smaller rect.", this);
            }
        }

        private void ReportCanvasThatDoesNotCoverTheScreen(Canvas rootCanvas)
        {
            if (rootCanvas.renderMode == RenderMode.WorldSpace)
            {
                Debug.LogError($"{nameof(SafeAreaRoot)} on '{name}' is under a World Space canvas, which has no screen rect to take a safe area from.", this);
                return;
            }

            if (rootCanvas.renderMode != RenderMode.ScreenSpaceCamera) return;

            var camera = rootCanvas.worldCamera;
            if (camera != null && camera.rect == new Rect(0f, 0f, 1f, 1f)) return;

            Debug.LogError($"{nameof(SafeAreaRoot)} on '{name}' is under a Screen Space - Camera canvas whose camera does not fill the screen, so the inset would be scaled by the viewport.", this);
        }

        private static bool IsFullStretch(RectTransform rectTransform)
        {
            return rectTransform.anchorMin == Vector2.zero
                   && rectTransform.anchorMax == Vector2.one
                   && rectTransform.offsetMin == Vector2.zero
                   && rectTransform.offsetMax == Vector2.zero;
        }

#if UNITY_EDITOR
        private static readonly Vector3[] _corners = new Vector3[4];

        private string _gizmoLabel = string.Empty;
        private Vector3 _gizmoLabelKey = new(float.NaN, float.NaN, float.NaN);

        private void OnDrawGizmos()
        {
            if (!_drawGizmos) return;

            var rectTransform = (RectTransform)transform;
            rectTransform.GetWorldCorners(_corners);
            var rootMin = _corners[0];
            var rootMax = _corners[2];

            Gizmos.color = OutlineColor;
            Gizmos.DrawLine(_corners[0], _corners[1]);
            Gizmos.DrawLine(_corners[1], _corners[2]);
            Gizmos.DrawLine(_corners[2], _corners[3]);
            Gizmos.DrawLine(_corners[3], _corners[0]);

            var banner = _bannerHeightUnits * rectTransform.lossyScale.y;
            var safeBottom = rootMin.y - banner;
            if (banner > 0f)
            {
                Gizmos.color = BannerColor;
                DrawBand(rootMin.x, safeBottom, rootMax.x, rootMin.y, rootMin.z);
            }

            var canvas = Canvas;
            if (canvas != null)
            {
                ((RectTransform)canvas.rootCanvas.transform).GetWorldCorners(_corners);
                var canvasMin = _corners[0];
                var canvasMax = _corners[2];

                Gizmos.color = InsetColor;
                if (HasInset(SafeAreaEdges.Bottom, safeBottom - canvasMin.y)) DrawBand(canvasMin.x, canvasMin.y, canvasMax.x, safeBottom, rootMin.z);
                if (HasInset(SafeAreaEdges.Top, canvasMax.y - rootMax.y)) DrawBand(canvasMin.x, rootMax.y, canvasMax.x, canvasMax.y, rootMin.z);
                if (HasInset(SafeAreaEdges.Left, rootMin.x - canvasMin.x)) DrawBand(canvasMin.x, safeBottom, rootMin.x, rootMax.y, rootMin.z);
                if (HasInset(SafeAreaEdges.Right, canvasMax.x - rootMax.x)) DrawBand(rootMax.x, safeBottom, canvasMax.x, rootMax.y, rootMin.z);
            }

            UnityEditor.Handles.Label(rootMin, GizmoLabel(rectTransform.rect.size));
        }

        private bool HasInset(SafeAreaEdges edge, float inset)
        {
            return SafeArea.Takes(_adjustEdges, edge) && inset > 0.01f;
        }

        private static void DrawBand(float xMin, float yMin, float xMax, float yMax, float z)
        {
            Gizmos.DrawCube(new Vector3((xMin + xMax) * 0.5f, (yMin + yMax) * 0.5f, z), new Vector3(xMax - xMin, yMax - yMin, 0f));
        }

        private string GizmoLabel(Vector2 size)
        {
            var key = new Vector3(Mathf.Round(size.x), Mathf.Round(size.y), Mathf.Round(_bannerHeightUnits));
            if (key == _gizmoLabelKey) return _gizmoLabel;

            _gizmoLabelKey = key;
            _gizmoLabel = $"safe {key.x:F0}×{key.y:F0}u · banner {key.z:F0}u";
            return _gizmoLabel;
        }
#endif
    }
}
