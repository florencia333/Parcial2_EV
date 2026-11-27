using System.Linq;
using TMPro;
using UnityEngine;

public class GallerySelector : MonoBehaviour
{
    [System.Serializable]
    public class ArtSet
    {
        public string title;

        [Tooltip("Color que se usa en modo prueba.")]
        public Color testColor = Color.green;

        [Tooltip("Carpeta dentro de Assets/Resources con las imágenes de esta colección (ej: Obras/ColeccionA). Se cargan ordenadas por nombre.")]
        public string resourcesFolder;

        [Tooltip("Alternativa: imágenes arrastradas a mano (se usan solo si no hay carpeta).")]
        public Texture2D[] images;
    }

    [Header("Modo")]
    [Tooltip("ON: cada colección pinta los lienzos de un color (prueba). OFF: muestra las imágenes.")]
    public bool testMode = true;

    [Header("Colecciones")]
    public ArtSet[] sets;

    [Header("Lienzos (los Quads donde se muestra cada obra)")]
    public Renderer[] slots;

    [Tooltip("ON: si el lienzo es hijo de un objeto 'Obra' (con el marco), se oculta ese objeto entero cuando sobra.")]
    public bool hideParentWhenEmpty = true;

    [Header("Opcional")]
    public TMP_Text titleLabel;
    public int startingSet = 0;

    public int CurrentSet { get; private set; } = -1;

    void Awake()
    {
        if (sets == null) return;
        foreach (var s in sets)
        {
            bool noImages = s.images == null || s.images.Length == 0;
            if (noImages && !string.IsNullOrEmpty(s.resourcesFolder))
                s.images = Resources.LoadAll<Texture2D>(s.resourcesFolder).OrderBy(t => t.name).ToArray();
        }
    }

    void Start()
    {
        Show(startingSet);
    }

    /// <summary>Se llama desde el On Click de los botones (0 = colección A, 1 = colección B).</summary>
    public void Show(int index)
    {
        Debug.Log("Show llamado: " + index + " | sets=" + (sets == null ? -1 : sets.Length));

        if (sets == null || index < 0 || index >= sets.Length) return;
        CurrentSet = index;
        ArtSet set = sets[index];
        Debug.Log($"Show {index} | testMode={testMode} | slots={slots.Length} | color={set.testColor}");

        for (int i = 0; i < slots.Length; i++)
        {
            bool hasImage = set.images != null && i < set.images.Length && set.images[i] != null;
            bool visible = testMode || hasImage;

            GameObject target = slots[i].gameObject;
            if (hideParentWhenEmpty && slots[i].transform.parent != null)
                target = slots[i].transform.parent.gameObject;
            target.SetActive(visible);
            if (!visible) continue;

            // .material = copia propia de este lienzo, así no se pisan entre sí
            Material m = slots[i].material;
            if (testMode)
            {
                m.mainTexture = null;
                m.color = set.testColor;
            }
            else
            {
                m.mainTexture = set.images[i];
                m.mainTextureScale = Vector2.one;
                m.mainTextureOffset = Vector2.zero;
                m.color = Color.white;
            }
        }

        if (titleLabel != null) titleLabel.text = set.title;
    }

    /// <summary>Botón "Al azar": elige una colección al azar (con 2 colecciones, a veces queda la misma).</summary>
    public void ShowRandom()
    {
        if (sets == null || sets.Length == 0) return;
        int next = Random.Range(0, sets.Length);
        if (sets.Length > 2 && next == CurrentSet) next = (next + 1) % sets.Length;
        Show(next);
    }
    [ContextMenu("TEST: colección A")] void TestA() { Show(0); }
    [ContextMenu("TEST: colección B")] void TestB() { Show(1); }
    [ContextMenu("TEST: al azar")] void TestRandom() { ShowRandom(); }
}