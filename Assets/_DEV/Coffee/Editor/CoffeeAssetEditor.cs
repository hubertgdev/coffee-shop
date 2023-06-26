using UnityEngine;
using UnityEditor;

namespace Game
{

    /// <summary>
    /// Custom editor for <see cref="CoffeeAsset"/> objects.
    /// </summary>
    [CustomEditor(typeof(CoffeeAsset))]
    public class CoffeeAssetEditor : Editor
    {

        #region Fields

        private const string SPRITE_PROP = "_sprite";

        private SerializedProperty _spriteProp = null;

        #endregion


        #region Lifecycle

        /// <summary>
        /// Called when this editor is loaded.
        /// </summary>
        private void OnEnable()
        {
            _spriteProp = serializedObject.FindProperty(SPRITE_PROP);
        }

        #endregion


        #region UI

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override bool HasPreviewGUI()
        {
            return _spriteProp.objectReferenceValue as Sprite != null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="previewArea"></param>
        public override void DrawPreview(Rect previewArea)
        {
            Sprite sprite = _spriteProp.objectReferenceValue as Sprite;
            if (sprite == null)
            {
                base.DrawPreview(previewArea);
                return;
            }

            GUI.DrawTexture(previewArea, sprite.texture, ScaleMode.ScaleToFit);
        }

        #endregion

    }

}