using UnityEngine;
using UnityEngine.AI;

public class BackgroundController : MonoBehaviour
{
    [SerializeField, Range(1f, 50f)]
    float scrollSpeed = 5f;

    [SerializeField]
    Transform background1;

    [SerializeField]
    Transform background2;

    [SerializeField]
    Camera targetCamera;

    private SpriteRenderer background1Renderer;
    private SpriteRenderer background2Renderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;
        
        if (background1 == null || background2 == null)
            return;

        background1Renderer = background1.GetComponent<SpriteRenderer>();
        background2Renderer = background2.GetComponent<SpriteRenderer>();
    }

    // BackgroundController.cs 수정 제안
    void Update()
    {
        if (background1 == null || background2 == null) return;

    // 1. 모든 배경을 동일하게 이동
        float moveAmount = GameManager.Instance.scrollSpeed * Time.deltaTime;
        background1.position += Vector3.left * moveAmount;
        background2.position += Vector3.left * moveAmount;

    // 2. 렌더러 너비를 미리 계산 (Start에서 미리 받아두면 더 좋음)
        float width = background1Renderer.bounds.size.x;

    // 3. 왼쪽으로 완전히 나간 배경을 오른쪽 끝으로 정확히 '너비만큼' 이동
        if (background1.position.x <= GetCameraLeftX() - (width / 2f))
        {
        // 단순히 뒤로 붙이는 게 아니라, 현재 background2 위치에서 정확히 width만큼 뒤에 배치
            background1.position = new Vector3(background2.position.x + width, background1.position.y, background1.position.z);
        }
    
        if (background2.position.x <= GetCameraLeftX() - (width / 2f))
        {
            background2.position = new Vector3(background1.position.x + width, background2.position.y, background2.position.z);
        }
    }

    // Update is called once per frame
    // void Update()
    // {
    //     if (background1 == null || background2 == null || background1Renderer == null || background2Renderer == null)
    //         return;

    //         MoveBackground(background1);
    //         MoveBackground(background2);

    //         RepositionIfOutside(background1, background1Renderer, background2Renderer);
    //         RepositionIfOutside(background2, background1Renderer, background2Renderer);
    // }

    // void MoveBackground(Transform bg)
    // {
    //     bg.position += Vector3.left * GameManager.Instance.scrollSpeed * Time.deltaTime;
        
    // }

    // void RepositionIfOutside(Transform movingBackground, SpriteRenderer movingRenderer, SpriteRenderer otherRenderer)
    // {
    //     if (movingRenderer.bounds.max.x > GetCameraLeftX())
    //         return;

    //     float newX = otherRenderer.bounds.max.x + movingRenderer.bounds.extents.x;
    //     movingBackground.position = new Vector3(newX, movingBackground.position.y, movingBackground.position.z);
    // }

    float GetCameraLeftX()
    {
        if (targetCamera == null)
            return float.NegativeInfinity;

        float distance = Mathf.Abs(targetCamera.transform.position.z - transform.position.z);
        return targetCamera.ViewportToWorldPoint(new Vector3(0f, 0.5f, distance)).x;
    }
}
