using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MekinARCoreSamples {
  public class SampleMenu : MonoBehaviour {
    [SerializeField, Tooltip("Whether to persist the menu across scene loads.")]
    bool _persistAcrossScenes = true;

    [SerializeField, Tooltip("Show the full list on startup instead of the collapsed button.")]
    bool _startOpen =  true;

    static SampleMenu s_instance;

    string[] _sceneNames;
    bool _open;
    Vector2 _scroll;

    GUIStyle _buttonStyle;
    GUIStyle _titleStyle;
    float _stylesBuiltForScale = -1f;

    void Awake() {
      if (_persistAcrossScenes) {
        // Coming back to the scene that owns the menu would otherwise create a duplicate.
        if (s_instance != null && s_instance != this) {
          Destroy(gameObject);
          return;
        }

        s_instance = this;
        DontDestroyOnLoad(gameObject);
      }

      _open = _startOpen;

      // SceneManager.GetSceneByBuildIndex only works for *loaded* scenes,
      // so read the paths from the build list instead.
      var count = SceneManager.sceneCountInBuildSettings;
      _sceneNames = new string[count];
      for (var i = 0; i < count; i++) {
        _sceneNames[i] = Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i));
      }
    }

    void OnDestroy() {
      if (s_instance == this) {
        s_instance = null;
      }
    }

    void OnGUI() {
      var scale = GetUiScale();
      EnsureStyles(scale);

      var safe = ScreenToGuiRect(Screen.safeArea);
      var pad = 8f * scale;
      var rowHeight = 48f * scale; // Android minimum touch target is 48dp

      if (!_open) {
        var toggleWidth = 140f * scale;
        var toggle = new Rect(safe.xMax - pad - toggleWidth, safe.y + pad, toggleWidth, rowHeight);
        if (GUI.Button(toggle, "Scenes", _buttonStyle)) {
          _open = true;
        }

        return;
      }

      var width = Mathf.Min(safe.width - 2f * pad, 480f * scale);
      var panel = new Rect(safe.xMax - pad - width, safe.y + pad, width, safe.height - 2f * pad);

      using (new GUILayout.AreaScope(panel, GUIContent.none, GUI.skin.box)) {
        using (new GUILayout.HorizontalScope()) {
          GUILayout.Label("Scenes", _titleStyle, GUILayout.Height(rowHeight));
          if (GUILayout.Button("Close", _buttonStyle, GUILayout.Width(120f * scale), GUILayout.Height(rowHeight))) {
            _open = false;
          }
        }

        GUILayout.Space(pad);

        using (var scrollView = new GUILayout.ScrollViewScope(_scroll)) {
          _scroll = scrollView.scrollPosition;

          var activeIndex = SceneManager.GetActiveScene().buildIndex;
          for (var i = 0; i < _sceneNames.Length; i++) {
            var wasEnabled = GUI.enabled;
            GUI.enabled = i != activeIndex; // can't "load" the scene you're already in

            var label = i == activeIndex ? $"{_sceneNames[i]}  (current)" : _sceneNames[i];
            if (GUILayout.Button(label, _buttonStyle, GUILayout.Height(rowHeight))) {
              _open = false;
              SceneManager.LoadScene(i);
            }

            GUI.enabled = wasEnabled;
          }
        }
      }
    }

    // 160 dpi is Android's baseline density (1dp == 1px).
    static float GetUiScale() => Screen.dpi > 0f ? Mathf.Max(1f, Screen.dpi / 160f) : 1f;

    // Screen.safeArea has a bottom-left origin; IMGUI uses top-left.
    static Rect ScreenToGuiRect(Rect r) => new(r.x, Screen.height - r.yMax, r.width, r.height);

    void EnsureStyles(float scale) {
      if (_buttonStyle != null && Mathf.Approximately(scale, _stylesBuiltForScale)) {
        return;
      }

      _buttonStyle = new GUIStyle(GUI.skin.button) {
        fontSize = Mathf.RoundToInt(18f * scale),
        alignment = TextAnchor.MiddleLeft,
        padding = new RectOffset(
          Mathf.RoundToInt(12f * scale), Mathf.RoundToInt(12f * scale),
          Mathf.RoundToInt(6f * scale), Mathf.RoundToInt(6f * scale)),
      };

      _titleStyle = new GUIStyle(GUI.skin.label) {
        fontSize = Mathf.RoundToInt(22f * scale),
        fontStyle = FontStyle.Bold,
        alignment = TextAnchor.MiddleLeft,
      };

      _stylesBuiltForScale = scale;
    }
  }
}
