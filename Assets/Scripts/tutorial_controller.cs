using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using System;

public class tutorial_controller : MonoBehaviour
{

    public enum TutorialType {GroundPound, Shield}
    private TextMeshPro[] components;

    public bool HideTutorial = false;

    public follow_player camera_tracking;

    public GameObject textCanvas;
    public TextMeshProUGUI tutorialText;

    public PlayerController playerController;

    [TextArea] public string groundPoundMessage = "You got the Iron Boots (c)! Jump and press s to ground pound.";
    [TextArea] public string shieldMessage = "You recovered your magic armor set! Left click to cast a shield and deflect incoming threats.";

    public bool waitingForGroundPound = true;

    private bool shownGroundPound = false;
    private bool shownShield = false;

    public FireballLauncher tutorialFireballLauncher;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // components = text.GetComponentsInChildren<TextMeshPro>();
        // foreach (TextMeshPro component in components) component.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }



    public void showTutorial(TutorialType type)
    {
        // if(HideTutorial) return;
        // HideTutorial = true;
        // StartCoroutine(RunTutorial());

        if(type == TutorialType.GroundPound)
        {
            if (shownGroundPound)
            {
                return;
            }
            shownGroundPound = true;
        }
        else if(type == TutorialType.Shield)
        {
            if (shownShield)
            {
                return;
            }
            shownShield = true;
        }
        StartCoroutine(RunTutorial(type));
    }


    IEnumerator RunTutorial(TutorialType type)
    {
        camera_tracking.ZoomOntoPlayer();
        // foreach (TextMeshPro component in components)
        // {
        //     component.alpha = 1f;
        //     component.enabled = true;
        // }

        if (tutorialText)
        {
            tutorialText.text = (type == TutorialType.GroundPound) ? groundPoundMessage : shieldMessage;
        }


        textCanvas.SetActive(true);

        playerController.canMoveHorizontally = false;



        if(type == TutorialType.GroundPound)
        {
            yield return new WaitUntil(() => playerController.isGroundPounding);
            yield return new WaitUntil(() => !playerController.isGroundPounding);
            playerController.canMoveHorizontally = true;
        }
        else if(type == TutorialType.Shield)
        {
            bool fireballBlocked = false;
            tutorialFireballLauncher.fireRate = 2.0f;
            tutorialFireballLauncher.nextFireTime = Time.time + 1.0f;
            Action onBlocked = () => fireballBlocked = true;
            Fireball.OnFireballBlocked += onBlocked;
            yield return new WaitUntil(() => fireballBlocked);
            Fireball.OnFireballBlocked -= onBlocked;
        }
        else
        {
            yield return new WaitForSeconds(5f);
        }

        playerController.canMoveHorizontally = true;


        camera_tracking.ResetPlayerZoom();
        yield return StartCoroutine(HideText());
    }


    IEnumerator HideText()
    {
        // for (float i = 1; i > 0; i-=0.05f)
        // {
        //     foreach (TextMeshPro component in components)
        //         component.alpha = i;
        //     yield return new WaitForSeconds(0.1f);
        // }
        yield return new WaitForSeconds(1f);
        textCanvas.SetActive(false);
    }

    // public void OnTriggerEnter2D(Collider2D collision)
    // {
    //     if (HideTutorial) return;
        
    //     if (collision.gameObject.name == "Player")
    //     {
    //         camera_tracking.ZoomOntoPlayer();
    //         foreach (TextMeshPro component in components) component.enabled = true;
    //     }
    // }

    // public void OnTriggerExit2D(Collider2D collision)
    // {
    //     if (HideTutorial) return;

    //     if (collision.gameObject.name == "Player")
    //     {
    //         camera_tracking.ResetPlayerZoom();
    //         HideTutorial = true;
    //         StartCoroutine(HideText());
    //     }
    // }
}
