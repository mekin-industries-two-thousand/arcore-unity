using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace Mekin.ArCore.Editor {
  [CustomEditor(typeof(AugmentedImageDatabaseSource))]
  public class AugmentedImageDatabaseSourceEditor : UnityEditor.Editor {
    Cli.Result? _lastResult;

    ReorderableList _list;

    static class Content {
      public static readonly GUIContent GenerateButton = new(
        "Generate Runtime Database",
        tooltip: "Runs the arcoreimg command line tool to generate the runtime database used by ARCore.");

      public static readonly GUIContent RuntimeDatabase = new(
        "Runtime Database",
        tooltip: "The generated database that can be used with ARCore at runtime");
    }

    static class Style {
      public static readonly GUIStyle ErrorStyle = new(EditorStyles.textArea);

      static Style() {
        ErrorStyle.normal.textColor = Color.red;
        ErrorStyle.focused.textColor = Color.red;
        ErrorStyle.hover.textColor = Color.red;
      }
    }

    void OnEnable() {
      var entries = serializedObject.FindProperty(nameof(AugmentedImageDatabaseSource.Entries));
      _list = new ReorderableList(
        serializedObject,
        entries,
        draggable: true,
        displayHeader: true,
        displayAddButton: true,
        displayRemoveButton: true);

      _list.drawHeaderCallback = rect => EditorGUI.LabelField(rect, "Entries");
      _list.elementHeightCallback = index => {
        var element = entries.GetArrayElementAtIndex(index);
        return EditorGUI.GetPropertyHeight(element, includeChildren: true);
      };
      _list.drawElementCallback = (rect, index, active, focused) => {
        var element = entries.GetArrayElementAtIndex(index);
        rect.y += 2;
        EditorGUI.PropertyField(rect, element, GUIContent.none, includeChildren: true);
      };
      _list.onAddCallback = list => {
        var array = list.serializedProperty;

        var index = array.arraySize;
        array.InsertArrayElementAtIndex(index);

        var entry = array.GetArrayElementAtIndex(index);
        entry.FindPropertyRelative(nameof(AugmentedImageDatabaseSource.Entry.Image)).objectReferenceValue = null;
        entry.FindPropertyRelative(nameof(AugmentedImageDatabaseSource.Entry.SpecifyPhysicalWidth)).boolValue = false;
        entry.FindPropertyRelative(nameof(AugmentedImageDatabaseSource.Entry.PhysicalWidth)).floatValue = 0;
        entry.FindPropertyRelative(nameof(AugmentedImageDatabaseSource.Entry.HasScore)).boolValue = false;
        entry.FindPropertyRelative(nameof(AugmentedImageDatabaseSource.Entry.Score)).intValue = 0;

        serializedObject.ApplyModifiedProperties();
      };
    }

    public override void OnInspectorGUI() {
      serializedObject.Update();

      EditorGUILayout.HelpBox(
        message: $"An Augmented Image Database is constructed from an Augmented Image Database Source. " +
                 $"This \"source\" consists of a series of images, names, and optionally physical width. " +
                 $"You can then generate an Augmented Image Database by clicking the \"{Content.GenerateButton.text}\" button. " +
                 $"This invokes Google's arcoreimg command line tool; " +
                 $"the resulting {nameof(AugmentedImageDatabase)} is all you need to reference at runtime to use image tracking." +
                 $"\n\n" +
                 $"Additionally, the arcoreimg tool generates an \"image list\" that contains metadata about the source images in the database. " +
                 $"This is not required to use image tracking, but may be useful to correlate an image detected at runtime to its source.",
        type: MessageType.Info);

      _list.DoLayoutList();

      var db = serializedObject.FindProperty(nameof(AugmentedImageDatabaseSource._augmentedImageDatabase));
      EditorGUILayout.PropertyField(db, Content.RuntimeDatabase);

      var source = (AugmentedImageDatabaseSource) target;
      var isCliAvailable = ArCoreImg.IsAvailabile;
      var enabled =
        isCliAvailable &&
        source.Entries?.Length > 0 &&
        source.Entries!.All(e => e.Image);

      if (source.Entries?.Length > 0 && source.Entries.Any(e => e.Image == null)) {
        EditorGUILayout.HelpBox("All entries require an image.", MessageType.Error);
      }

      using (new EditorGUI.DisabledScope(!enabled)) {
        if (GUILayout.Button(Content.GenerateButton)) {
          var outputPath = Path.Combine(Path.GetDirectoryName(AssetDatabase.GetAssetPath(source))!, $"{Path.GetFileNameWithoutExtension(source.name)}.imgdb");
          var result = ArCoreImg.BuildDb(source.Entries!.Select(e => new ArCoreImg.Entry {
            Name = e.Name,
            Path = Path.GetFullPath(AssetDatabase.GetAssetPath(e.Image)),
            PhysicalWidthInMeters = e.SpecifyPhysicalWidth ? e.PhysicalWidth : null
          }), Path.GetFullPath(outputPath), out var scores);

          _lastResult = result;

          if (result.ExitCode == 0) {
            var entries = serializedObject.FindProperty(nameof(AugmentedImageDatabaseSource.Entries));
            var arraySize = entries.arraySize;
            if (scores?.Length == arraySize) {
              for (var i = 0; i < arraySize; i++) {
                var entry = entries.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative(nameof(AugmentedImageDatabaseSource.Entry.HasScore)).boolValue = true;
                entry.FindPropertyRelative(nameof(AugmentedImageDatabaseSource.Entry.Score)).intValue = scores[i];
              }
            }

            AssetDatabase.Refresh();
            db.objectReferenceValue = AssetDatabase.LoadAssetAtPath<AugmentedImageDatabase>(outputPath);
          }
        }
      }

      if (isCliAvailable) {
        var content = "";
        if (_lastResult.HasValue) {
          if (_lastResult.Value.ExitCode != 0) {
            EditorGUILayout.HelpBox($"arcoreimg exited with code {_lastResult.Value.ExitCode}", MessageType.Error);
            content = _lastResult?.StdErr;
          } else {
            EditorGUILayout.HelpBox($"arcoreimg exited with code {_lastResult.Value.ExitCode}", MessageType.Info);
            content = _lastResult?.StdOut;
          }
        }

        using (new EditorGUI.DisabledScope()) {
          EditorGUILayout.LabelField("arcoreimg output:");
          EditorGUILayout.TextArea(
            content,
            _lastResult.HasValue && _lastResult.Value.ExitCode != 0 ? Style.ErrorStyle : EditorStyles.textArea,
            GUILayout.Height(150)
          );
        }
      } else {
        if (GUILayout.Button("Configure arcoreimg")) {
          SettingsService.OpenProjectSettings(Settings.MenuPath);
        }
      }

      serializedObject.ApplyModifiedProperties();
    }
  }

  [CustomPropertyDrawer(typeof(AugmentedImageDatabaseSource.Entry))]
  public class AugmentedImageDatabaseSourceEntryPropertyDrawer : PropertyDrawer {
    static class GuiContent {
      public static readonly GUIContent Width = new("Physical Width", "If enabled, specifies the physical width in meters (optional)");
      public static readonly GUIContent Score = new("Score", "Score assigned by the arcoreimg cli tool (updated after generating the image database).");
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label) {
      var line = EditorGUIUtility.singleLineHeight;
      var spacing = EditorGUIUtility.standardVerticalSpacing;

      return line * 3 + spacing * 2;
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
      using (new EditorGUI.PropertyScope(position, label, property)) {
        var line = EditorGUIUtility.singleLineHeight;
        var spacing = EditorGUIUtility.standardVerticalSpacing;

        var row1 = new Rect(position.x, position.y, position.width, line);
        var row2 = new Rect(position.x, row1.yMax + spacing, position.width, line);
        var row3 = new Rect(position.x, row2.yMax + spacing, position.width, line);

        var widthProp = property.FindPropertyRelative(nameof(AugmentedImageDatabaseSource.Entry.PhysicalWidth));
        var name = property.FindPropertyRelative(nameof(AugmentedImageDatabaseSource.Entry.Name));
        var specifyWidth = property.FindPropertyRelative(nameof(AugmentedImageDatabaseSource.Entry.SpecifyPhysicalWidth));
        var image = property.FindPropertyRelative(nameof(AugmentedImageDatabaseSource.Entry.Image));
        var hasScore = property.FindPropertyRelative(nameof(AugmentedImageDatabaseSource.Entry.HasScore));
        var score = property.FindPropertyRelative(nameof(AugmentedImageDatabaseSource.Entry.Score));

        var imageRect = new Rect(row1.x, row1.y, row1.width / 2, row1.height);
        using (var changeCheck = new EditorGUI.ChangeCheckScope()) {
          var oldValue = image.objectReferenceValue;
          EditorGUI.PropertyField(imageRect, image, GUIContent.none);

          // If assigning from null for the first time, copy the name from the image
          if (changeCheck.changed &&
              oldValue == null &&
              image.objectReferenceValue != null &&
              string.IsNullOrEmpty(name.stringValue)) {
            name.stringValue = image.objectReferenceValue.name;
          }
        }
        EditorGUI.PropertyField(new Rect(imageRect.xMax + 8, imageRect.y, imageRect.width - 8, imageRect.height), name,
          GUIContent.none);

        var leftWidth = Math.Max(96, Math.Min(96, row2.width / 2 - 2));
        var labelRect = new Rect(row2.x, row2.y, leftWidth, row2.height);
        EditorGUI.LabelField(labelRect, GuiContent.Width);
        var toggleRect = new Rect(labelRect.xMax + 2, row2.y, 20, row2.height);
        specifyWidth.boolValue =
          EditorGUI.Toggle(toggleRect, specifyWidth.boolValue);
        using (new EditorGUI.DisabledScope(!specifyWidth.boolValue)) {
          var left = toggleRect.xMax + 8;
          EditorGUI.PropertyField(new Rect(left, row2.y, row2.width - left, row2.height), widthProp, GUIContent.none);
        }

        using (new EditorGUI.DisabledScope(true)) {
          if (hasScore.boolValue) {
            EditorGUI.PropertyField(row3, score, GuiContent.Score);
          } else {
            EditorGUI.LabelField(row3, "(regenerate database to obtain score)");
          }
        }
      }
    }
  }
}
