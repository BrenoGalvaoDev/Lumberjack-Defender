using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using System.Threading.Tasks;
using Unity.Services.Authentication;

public class LoginManager : MonoBehaviour
{
    #region References
    Authenticator authenticator;


    #endregion

    #region Components

    [Header("Manager Components")]
    [SerializeField] Text statusText;

    [Header("Login Components")]
    [SerializeField] GameObject loginPanel;

    #endregion
    private void Awake()
    {
        authenticator = GameObject.FindGameObjectsWithTag("UPSManager")[0].GetComponent<Authenticator>();
    }

    private void OnEnable()
    {
        authenticator.OnUnitySignInSuccess += UnityLoginEvent;
    }
    private void OnDisable()
    {
        authenticator.OnUnitySignInSuccess -= UnityLoginEvent;
    }

    #region Login with Unity Services

    public async void LoginWithUnityServices()
    {
        await authenticator.StartPlayerAccountsSignInAsync();
    }

    public void UnityLoginEvent()
    {
        if (AuthenticationService.Instance.IsSignedIn)
        {
            statusText.text = "Login bem-sucedido!";
            loginPanel.SetActive(false);
            SceneManager.LoadSceneAsync("Menu Scene");
        }
        else
        {
            statusText.text = "Falha no login com Unity Services.";
        }
    }

    #endregion

    #region Coroutines
    IEnumerator ResetStatusTxt()
    {
        yield return new WaitForSeconds(3);
        if(statusText != null) statusText.text = "";
    }

    #endregion

    public void LoadSceneOffline(string scene)
    {
        SceneManager.LoadSceneAsync(scene);
    }
}
