using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

[ExecuteAlways]
[RequireComponent(typeof(SpriteShapeController))]
public class WaterShapeController : MonoBehaviour
{
    [Header("Wave Settings")]
    [Range(1, 100)]
    public int wavesCount = 12;
    public int cornersCount = 2;

    [Header("Spring Physics")]
    public float stiffness = 120f;
    public float dampening = 4f;
    [Range(0f, 0.5f)]
    public float spread = 0.05f;

    [Header("Wave Point Prefab & Parent")]
    public GameObject wavePointPrefab;
    public Transform wavePointsParent;

    private SpriteShapeController spriteShapeController;
    private readonly List<WaterSpring> springs = new List<WaterSpring>();
    private bool isRebuilding = false;

    private void OnEnable()
    {
        spriteShapeController = GetComponent<SpriteShapeController>();
    }

    private void OnValidate()
    {
        spriteShapeController = GetComponent<SpriteShapeController>();
        if (!isRebuilding && gameObject.activeInHierarchy)
        {
            StartCoroutine(RebuildWavesRoutine());
        }
    }

    private void Start()
    {
        spriteShapeController = GetComponent<SpriteShapeController>();
        if (Application.isPlaying)
        {
            BuildWavesAndSprings();
        }
    }

    private IEnumerator RebuildWavesRoutine()
    {
        isRebuilding = true;
        yield return null;

        if (wavePointsParent != null)
        {
            for (int i = wavePointsParent.childCount - 1; i >= 0; i--)
            {
                DestroyImmediate(wavePointsParent.GetChild(i).gameObject);
            }
        }

        CreateWavePoints();
        isRebuilding = false;
    }

    public void CreateWavePoints()
    {
        if (spriteShapeController == null)
            spriteShapeController = GetComponent<SpriteShapeController>();

        Spline spline = spriteShapeController.spline;
        if (spline.GetPointCount() < 4) return;

        // Remove existing intermediate wave points between top-left (1) and top-right
        int topRightIndex = spline.GetPointCount() - 1;
        for (int i = topRightIndex - 1; i > 1; i--)
        {
            spline.RemovePointAt(i);
        }

        Vector3 leftTopPos = spline.GetPosition(1);
        Vector3 rightTopPos = spline.GetPosition(spline.GetPointCount() - 1);
        float totalWidth = rightTopPos.x - leftTopPos.x;
        float spacing = totalWidth / (wavesCount + 1);

        // Insert from last to first at cornersCount index so points stay ordered left-to-right
        for (int i = wavesCount; i >= 1; i--)
        {
            float xPos = leftTopPos.x + spacing * i;
            Vector3 newPointPos = new Vector3(xPos, leftTopPos.y, leftTopPos.z);
            spline.InsertPointAt(cornersCount, newPointPos);
            spline.SetCorner(cornersCount, false);
            spline.SetHeight(cornersCount, 0.1f);
        }

        for (int i = 0; i < spline.GetPointCount(); i++)
        {
            if (i == 0 || i == 1 || i == spline.GetPointCount() - 1)
            {
                spline.SetTangentMode(i, ShapeTangentMode.Linear);
            }
            else
            {
                spline.SetTangentMode(i, ShapeTangentMode.Continuous);
            }
        }

        for (int i = 2; i < spline.GetPointCount() - 1; i++)
        {
            SmoothSplinePoint(spline, i);
        }
    }

    private void SmoothSplinePoint(Spline spline, int index)
    {
        Vector3 current = spline.GetPosition(index);
        Vector3 prev = spline.GetPosition(index - 1);
        Vector3 next = spline.GetPosition(index + 1);

        Vector3 forward = (next - current).normalized;
        Vector3 backward = (prev - current).normalized;
        float scale = Mathf.Min((next - current).magnitude, (prev - current).magnitude) * 0.33f;

        spline.SetLeftTangent(index, backward * scale);
        spline.SetRightTangent(index, forward * scale);
    }

    private void BuildWavesAndSprings()
    {
        CreateWavePoints();
        springs.Clear();

        if (wavePointPrefab == null || wavePointsParent == null) return;

        Spline spline = spriteShapeController.spline;
        int waveStartIndex = 2;
        int waveEndIndex = spline.GetPointCount() - 2;

        int springIdx = 0;
        for (int i = waveStartIndex; i <= waveEndIndex; i++)
        {
            Vector3 splinePos = spline.GetPosition(i);
            GameObject pointObj = Instantiate(wavePointPrefab, wavePointsParent);
            pointObj.transform.localPosition = splinePos;

            WaterSpring spring = pointObj.GetComponent<WaterSpring>();
            if (spring != null)
            {
                spring.Init(spriteShapeController, springIdx);
                springs.Add(spring);
            }
            springIdx++;
        }
    }

    public void Splash(int index, float speed)
    {
        if (index >= 0 && index < springs.Count)
        {
            springs[index].velocity += speed;
        }
    }

    private void FixedUpdate()
    {
        if (!Application.isPlaying || springs.Count == 0) return;

        foreach (WaterSpring spring in springs)
        {
            spring.SpringUpdate(stiffness, dampening);
        }

        float[] leftDeltas = new float[springs.Count];
        float[] rightDeltas = new float[springs.Count];

        for (int i = 0; i < springs.Count; i++)
        {
            if (i > 0)
            {
                leftDeltas[i] = spread * (springs[i].height - springs[i - 1].height);
                springs[i - 1].velocity += leftDeltas[i];
            }

            if (i < springs.Count - 1)
            {
                rightDeltas[i] = spread * (springs[i].height - springs[i + 1].height);
                springs[i + 1].velocity += rightDeltas[i];
            }
        }

        foreach (WaterSpring spring in springs)
        {
            spring.WavePointUpdate();
        }
    }
}