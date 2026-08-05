using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    [Header("Configuración de Textura")]
    [Tooltip("Asigna aquí la imagen del laberinto")]
    public Texture2D mazeImage;

    [Header("Configuración de Objetos")]
    [Tooltip("El prefab que se usará como bloque de pared (un Cubo)")]
    public GameObject wallPrefab;

    [Header("Escala y Umbral")]
    [Tooltip("Tamaño de cada bloque en unidades de Unity")]
    public float cellSize = 1f;

    [Tooltip("Altura de las paredes")]
    public float wallHeight = 2f;

    [Tooltip("Muestreo: salta píxeles para imágenes muy grandes. 1 = lee cada píxel")]
    public int sampleStep = 4;

    [Tooltip("Los colores con brillo inferior a este valor se considerarán paredes (0 = negro, 1 = blanco)")]
    [Range(0f, 1f)]
    public float colorThreshold = 0.5f;

    [ContextMenu("Generar Laberinto")]
    public void GenerateMaze()
    {
        ClearMaze();

        if (mazeImage == null || wallPrefab == null)
        {
            Debug.LogError("Por favor asigna la imagen del laberinto y el Wall Prefab en el Inspector.");
            return;
        }

        int width = mazeImage.width;
        int height = mazeImage.height;

        // Crear un objeto contenedor para mantener limpia la escena
        GameObject mazeParent = new GameObject("GeneratedMaze");
        mazeParent.transform.position = transform.position;

        int wallsCreated = 0;

        for (int x = 0; x < width; x += sampleStep)
        {
            for (int y = 0; y < height; y += sampleStep)
            {
                Color pixelColor = mazeImage.GetPixel(x, y);

                // Si el píxel es oscuro (negro/pared)
                if (pixelColor.grayscale < colorThreshold)
                {
                    Vector3 position = new Vector3(
                        (x / (float)sampleStep) * cellSize,
                        wallHeight / 2f,
                        (y / (float)sampleStep) * cellSize
                    );

                    GameObject wall = Instantiate(wallPrefab, position + transform.position, Quaternion.identity, mazeParent.transform);
                    wall.transform.localScale = new Vector3(cellSize, wallHeight, cellSize);
                    wallsCreated++;
                }
            }
        }

        Debug.Log($"¡Laberinto generado con éxito! Se crearon {wallsCreated} bloques de pared.");
    }

    [ContextMenu("Limpiar Laberinto")]
    public void ClearMaze()
    {
        GameObject existingMaze = GameObject.Find("GeneratedMaze");
        if (existingMaze != null)
        {
            DestroyImmediate(existingMaze);
        }
    }
}