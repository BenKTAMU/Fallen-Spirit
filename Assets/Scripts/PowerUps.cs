using UnityEngine;

public class PowerUps : MonoBehaviour
{
    public bool hasBoots = false;

    public bool hasArmor = false;

    public bool hasHelmet = false;

    public GameObject boots;

    public GameObject armor;

    public GameObject helmet;

    public AudioSource PickupItemPlayer;
    public AudioClip PickupItem;

    public GameObject helmetLight;

    public tutorial_controller tutorialController;

    public PlayerController playerController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (hasHelmet && !helmetLight.activeSelf)
        {
            helmetLight.SetActive(true);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("boots"))
        {
            hasBoots = true;
            boots.SetActive(false);
            PickupItemPlayer.PlayOneShot(PickupItem);
            tutorialController.showTutorial(tutorial_controller.TutorialType.GroundPound);
            playerController.UpdateRunAnimation();
        }
        else if (collision.gameObject.CompareTag("armor"))
        {
            hasArmor = true;
            armor.SetActive(false);
            PickupItemPlayer.PlayOneShot(PickupItem);
            tutorialController.showTutorial(tutorial_controller.TutorialType.Shield);
            playerController.UpdateRunAnimation();
        }
        else if (collision.gameObject.CompareTag("helmet"))
        {
            hasHelmet = true;
            helmetLight.SetActive(true);
            helmet.SetActive(false);
            PickupItemPlayer.PlayOneShot(PickupItem);
            playerController.UpdateRunAnimation();
        }
    }
}
