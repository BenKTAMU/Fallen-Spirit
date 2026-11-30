using UnityEngine;

public class LauncherActivator : MonoBehaviour
{

    public FireballLauncher toActivate;
    public FireballLauncher toDeactivate;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if(toActivate != null)
            {
                toActivate.enabled = true;
            }
            if(toDeactivate != null)
            {
                toDeactivate.enabled = false;
            }
            
        }
    }
}
