using UnityEngine;

namespace SVS.Rendering
{

    /// <summary>
    /// Represents a modifiable texture and its associated sprite data
    /// </summary>
    public class ModifiableTexture
    {
        private Texture2D texture;
        private Sprite sprite;
        private Vector2 pivot;
        private float pixelsPerUnit;
        /// <summary>
        /// Duplicated Texture has the same dimensions as the Sprite (not the original texture).
        /// We do this to save memory.
        /// </summary>
        public Texture2D Texture => texture;
        public Sprite Sprite => sprite;
        /// <summary>
        /// Creates a new ModifiableTexture by copying from an existing sprite.
        /// The created texture will match the sprite's rect dimensions, not the full source texture dimensions.
        /// This optimizes memory usage by only copying the relevant portion of the texture used by the sprite.
        /// </summary>
        /// <param name="sourceSprite">The source sprite to copy from. Cannot be null.</param>
        /// <param name="filterMode">The filter mode for the new texture. Defaults to Point filtering.</param>
        /// <returns>A new ModifiableTexture instance containing only the sprite's used portion of the texture.</returns>
        /// <remarks>
        /// For example, if a sprite uses only a 32x32 section of a 1024x1024 texture,
        /// the created ModifiableTexture will contain a 32x32 texture, saving significant memory.
        /// </remarks>
        /// <exception cref="System.ArgumentNullException">Thrown when sourceSprite is null.</exception>
        public static ModifiableTexture CreateFromSprite(Sprite sourceSprite, FilterMode filterMode = FilterMode.Point)
        {
            if (sourceSprite == null)
                throw new System.ArgumentNullException(nameof(sourceSprite));

            Rect spriteRect = sourceSprite.rect;

            if (sourceSprite.texture == null)
                throw new System.ArgumentNullException(nameof(sourceSprite));

            // Create texture matching sprite dimensions
            Texture2D newTexture = new Texture2D(
                (int)spriteRect.width,
                (int)spriteRect.height,
                TextureFormat.RGBA32,
                false);

            newTexture.filterMode = filterMode;

            // Copy pixels from source sprite
            Color[] pixels = sourceSprite.texture.GetPixels(
                (int)spriteRect.x,
                (int)spriteRect.y,
                (int)spriteRect.width,
                (int)spriteRect.height);

            newTexture.SetPixels(pixels);
            newTexture.Apply();

            // Convert pivot from texture space to normalized space
            Vector2 normalizedPivot = new Vector2(
                sourceSprite.pivot.x / spriteRect.width,
                sourceSprite.pivot.y / spriteRect.height
            );

            return new ModifiableTexture(newTexture, normalizedPivot, sourceSprite.pixelsPerUnit);
        }

        public bool[][] GetPixelStates()
        {
            bool[][] texturePixelsState = new bool[texture.height][];
            for (int y = 0; y < texture.height; y++)
            {
                texturePixelsState[y] = new bool[texture.width];
                for (int x = 0; x < texture.width; x++)
                {
                    texturePixelsState[y][x] = texture.GetPixel(x, y).a > 0.5f;
                }
            }
            return texturePixelsState;
        }

        /// <summary>
        /// Creates a new ModifiableTexture with the specified dimensions
        /// </summary>
        public static ModifiableTexture CreateEmpty(int width, int height, TextureFormat format = TextureFormat.RGBA32,
            FilterMode filterMode = FilterMode.Point, Vector2? pivot = null, float pixelsPerUnit = 100f)
        {
            if (width <= 0 || height <= 0)
                throw new System.ArgumentException("Width and height must be greater than zero");
            Texture2D newTexture = new Texture2D(width, height, format, false);
            newTexture.filterMode = filterMode;
            return new ModifiableTexture(newTexture, pivot ?? new Vector2(0.5f, 0.5f), pixelsPerUnit);
        }

        private ModifiableTexture(Texture2D texture, Vector2 pivot, float pixelsPerUnit)
        {
            this.texture = texture;
            this.pivot = pivot;
            this.pixelsPerUnit = pixelsPerUnit;

            RecreateSprite();
        }

        private void RecreateSprite()
        {
            sprite = Sprite.Create(
                texture,
                new Rect(0, 0, texture.width, texture.height),
                pivot,
                pixelsPerUnit, 0, SpriteMeshType.Tight, Vector4.zero, true);
        }

        /// <summary>
        /// Converts a world position to texture coordinates
        /// </summary>
        public Vector2Int WorldToTexturePosition(Vector2 worldPosition, Transform transform)
        {
            Vector2 localPosition = transform.InverseTransformPoint(worldPosition);

            // Calculate normalized position considering pivot
            Vector2 normalizedPos = new Vector2(
                localPosition.x * pixelsPerUnit / texture.width + pivot.x,
                localPosition.y * pixelsPerUnit / texture.height + pivot.y
            );

            return new Vector2Int(
                Mathf.FloorToInt(texture.width * normalizedPos.x),
                Mathf.FloorToInt(texture.height * normalizedPos.y)
            );
        }

        // Helper method to convert texture space to world space
        public Vector2 TextureToWorldSpace(Vector2Int texturePosition, Transform transform)
        {
            // Convert from texture to local space (relative to pivot)
            Vector2 localPos = (texturePosition - sprite.pivot) / sprite.pixelsPerUnit;
            // Transform to world space
            return transform.TransformPoint(localPos);
        }

        /// <summary>
        /// Checks if the given texture coordinates are within bounds
        /// </summary>
        public bool IsValidTexturePosition(Vector2Int texturePosition)
        {
            return texturePosition.x >= 0 && texturePosition.x < texture.width &&
                   texturePosition.y >= 0 && texturePosition.y < texture.height;
        }

        /// <summary>
        /// Sets the color of a pixel at the specified texture coordinates
        /// </summary>
        public bool SetPixel(Vector2Int texturePosition, Color color)
        {
            if (!IsValidTexturePosition(texturePosition))
                return false;

            texture.SetPixel(texturePosition.x, texturePosition.y, color);
            return true;
        }

        public void ApplyPixelChange()
        {
            texture.Apply();
            //RecreateSprite();
        }

        /// <summary>
        /// Gets the color of a pixel at the specified texture coordinates
        /// </summary>
        public Color? GetPixel(Vector2Int texturePosition)
        {
            if (!IsValidTexturePosition(texturePosition))
                return null;

            return texture.GetPixel(texturePosition.x, texturePosition.y);
        }
    }
}