using UnityEngine;

public class makePopup : MonoBehaviour
{
    public GameObject[] popupPrefabs;
    public GameObject deathPopup;
    private float lastPopupTime;
    public float popupCooldown = 4f; // Minimum time between popups in seconds
    private bool diedyet = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public void SpawnPopup()
    {
        // Check cooldown
        if (Time.time < lastPopupTime + popupCooldown || diedyet)
            return;
        // pick a random prefab from the array
        GameObject popupPrefab = popupPrefabs[Random.Range(0, popupPrefabs.Length)];
        if(healthUIScript.health <= 0)
        {
            popupPrefab = deathPopup;
            diedyet = true;
        }
        // spawn as child of the canvas so it shows up in the UI
        GameObject popup = Instantiate(popupPrefab, transform.position, Quaternion.identity);
        popup.transform.SetParent(transform, false);
        popup.transform.localPosition = Vector3.zero;
        // Update the last popup time
        lastPopupTime = Time.time;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
