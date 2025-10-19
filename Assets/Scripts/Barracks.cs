using UnityEngine;
using UnityEngine.EventSystems;

public class Barracks : MonoBehaviour
{

    public GameObject troopPanel; // assign your UI panel in Inspector

    private void OnMouseDown()
    {
        Debug.Log("Barracks clicked");
        // This is called when the sprite is clicked
        if (troopPanel != null)
            troopPanel.SetActive(true);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("Sprite clicked!");
        if (troopPanel != null)
            troopPanel.SetActive(true);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

            if (hit.collider != null && hit.collider.gameObject == gameObject)
            {
                Debug.Log("Sprite clicked via Raycast!");
                togglePanel();
            }
        }
    }

    private void Awake()
    {
        troopPanel.SetActive(false); // Ensure the panel is hidden at start
    }

    public void togglePanel()
    {
        if (troopPanel != null)
            troopPanel.SetActive(!troopPanel.activeSelf);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

}
