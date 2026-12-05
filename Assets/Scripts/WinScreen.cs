using UnityEngine;


public class WinScreen : MonoBehaviour
{
    public Animator endingAnimator;
    public GameObject endingImageObject;
    public GameObject buttons;

    private bool animationFinished = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void OnEnable()
    {
        animationFinished = false;
        endingImageObject.SetActive(true);
        buttons.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (animationFinished)
        {
            return;
        }

        AnimatorStateInfo stateInfo = endingAnimator.GetCurrentAnimatorStateInfo(0);
        if (stateInfo.IsName("EndingAnim") && stateInfo.normalizedTime >= 1.0f)
        {
            animationFinished = true;
            endingImageObject.SetActive(false);
            buttons.SetActive(true);
        }
    }

    public void OnQuitClicked()
    {
        Application.Quit();
    }

    public void OnStartClicked()
    {
        Time.timeScale = 1f; 
        UnityEngine.SceneManagement.SceneManager.LoadScene("main-menu");
    }
}
