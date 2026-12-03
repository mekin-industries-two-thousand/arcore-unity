using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace Mekin.ArCore.Editor {
  [CustomEditor(typeof(AugmentedImageDatabaseList))]
  public class AugmentedImageDatabaseListEditor : UnityEditor.Editor {
    Cli.Result? _lastResult;

    ReorderableList _entryList;

    void OnEnable() {
      var entries = serializedObject.FindProperty(nameof(AugmentedImageDatabaseList.Entries));

      _entryList = new (
        serializedObject,
        entries,
        draggable: false,
        displayHeader: true,
        displayAddButton: false,
        displayRemoveButton: false);

      _entryList.drawHeaderCallback = rect => EditorGUI.LabelField(rect, "Entries");
      _entryList.elementHeightCallback = index =>
        EditorGUI.GetPropertyHeight(entries.GetArrayElementAtIndex(index), includeChildren: true) + 4;
      _entryList.drawElementCallback = (rect, index, _, _) => {
        if (index > 0) {
          EditorGUI.DrawRect(new Rect(rect.x, rect.y, rect.width, 1), new Color(.3f, .3f, .3f, 1));
        }

        rect.y += 4;
        EditorGUI.PropertyField(rect, entries.GetArrayElementAtIndex(index), GUIContent.none, includeChildren: true);
      };
    }

    public override void OnInspectorGUI() {
      serializedObject.Update();

      _entryList.DoLayoutList();

      serializedObject.ApplyModifiedProperties();
    }
  }

  [CustomPropertyDrawer(typeof(AugmentedImageDatabaseList.Entry))]
  public class AugmentedImageDatabaseListEntryPropertyDrawer : PropertyDrawer {
    static class Content {
      public static readonly GUIContent Name = new("Name");
      public static readonly GUIContent Source = new("Path of original image");
      public static readonly GUIContent Width = new("Physical Width (meters)");
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label) {
      var line = EditorGUIUtility.singleLineHeight;
      var spacing = EditorGUIUtility.standardVerticalSpacing;

      var hasPhysicalWidth = property.FindPropertyRelative(nameof(AugmentedImageDatabaseList.Entry.HasPhysicalWidth));
      return line * (hasPhysicalWidth.boolValue ? 3 : 2) + spacing * 2;
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
      using (new EditorGUI.PropertyScope(position, label, property)) {
        position = EditorGUI.PrefixLabel(position, label);

        var line = EditorGUIUtility.singleLineHeight;
        var spacing = EditorGUIUtility.standardVerticalSpacing;

        var row1 = new Rect(position.x, position.y, position.width, line);
        var row2 = new Rect(position.x, row1.yMax + spacing, position.width, line);
        var row3 = new Rect(position.x, row2.yMax + spacing, position.width, line);

        var name = property.FindPropertyRelative(nameof(AugmentedImageDatabaseList.Entry.Name));
        var sourcePath = property.FindPropertyRelative(nameof(AugmentedImageDatabaseList.Entry.SourcePath));
        var hasPhysicalWidth = property.FindPropertyRelative(nameof(AugmentedImageDatabaseList.Entry.HasPhysicalWidth));
        var physicalWidth = property.FindPropertyRelative(nameof(AugmentedImageDatabaseList.Entry.PhysicalWidthValue));

        EditorGUI.PropertyField(row1, name, Content.Name);
        EditorGUI.PropertyField(row2, sourcePath, Content.Source);
        if (hasPhysicalWidth.boolValue) {
          EditorGUI.PropertyField(row3, physicalWidth, Content.Width);
        }
      }
    }
  }
}
