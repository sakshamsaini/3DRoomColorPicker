using UnityEngine;
using UnityEngine.EventSystems;

public class WallSelector : MonoBehaviour
{
    private Renderer selectedRenderer;
    private WallColorPicker colorPicker;

    private Vector2 pointerDownPos;
    private bool isDragging;
    private float dragThreshold = 5f;

    private void Start()
    {
        colorPicker = FindObjectOfType<WallColorPicker>();
        if (colorPicker != null)
        {
            colorPicker.OnApply += ClearSelection; // clear highlight after Apply
        }

        // Make sure all child highlights are inactive initially
        foreach (var wall in GameObject.FindGameObjectsWithTag("Wall"))
        {
            foreach (Transform child in wall.transform)
            {
                child.gameObject.SetActive(false);
            }
        }
    }

    private void Update()
    {
        HandlePointerInput();
    }

    private void HandlePointerInput()
    {
        // Ignore clicks on UI
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        // Mouse
        if (Input.GetMouseButtonDown(0))
        {
            pointerDownPos = Input.mousePosition;
            isDragging = false;
        }

        if (Input.GetMouseButton(0))
        {
            if (Vector2.Distance(pointerDownPos, (Vector2)Input.mousePosition) > dragThreshold)
                isDragging = true;
        }

        if (Input.GetMouseButtonUp(0))
        {
            if (!isDragging)
                SelectWall();
        }

        // Touch
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                pointerDownPos = touch.position;
                isDragging = false;
            }

            if (touch.phase == TouchPhase.Moved)
            {
                if (Vector2.Distance(pointerDownPos, touch.position) > dragThreshold)
                    isDragging = true;
            }

            if (touch.phase == TouchPhase.Ended)
            {
                if (!isDragging)
                    SelectWall();
            }
        }
    }

    private void SelectWall()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Renderer hitRenderer = hit.collider.GetComponent<Renderer>();
            if (hitRenderer != null && hitRenderer.CompareTag("Wall"))
            {
                // Same wall clicked → toggle color panel
                if (selectedRenderer == hitRenderer)
                {
                    colorPicker.ToggleVisibility();
                    return;
                }

                // Clear previous highlight
                ClearHighlight();

                // Select new wall
                selectedRenderer = hitRenderer;

                // Enable child highlight plane (assume first child is highlight)
                if (selectedRenderer.transform.childCount > 0)
                {
                    selectedRenderer.transform.GetChild(0).gameObject.SetActive(true);
                }

                // Show color panel for this wall
                if (colorPicker != null)
                    colorPicker.ShowForMaterial(selectedRenderer.material);
            }
        }
    }

    private void ClearHighlight()
    {
        if (selectedRenderer != null && selectedRenderer.transform.childCount > 0)
        {
            selectedRenderer.transform.GetChild(0).gameObject.SetActive(false);
        }

        selectedRenderer = null;
    }

    // Called when user presses Apply
    public void ClearSelection()
    {
        ClearHighlight();
    }
}
