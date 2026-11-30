using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class SetFirstSelected : MonoBehaviour
{
    [Header("First Selected Options")]
    [SerializeField] private GameObject _mainMenuFirst;
    [SerializeField] private GameObject _settingsMenuFirst;
    // [SerializeField] private GameObject _settingsMenuSecond;
    [SerializeField] private GameObject _MenuDialogFirst;
    // [SerializeField] private GameObject _upsellMenuFirst;
    [SerializeField] private GameObject _quitMenuFirst;

    public void StartMainMenu()
    {
        EventSystem.current.SetSelectedGameObject(_mainMenuFirst);
    }

    public void OpenPauseMenu()
    {
        EventSystem.current.SetSelectedGameObject(_settingsMenuFirst);
    }

    //  public void SwitchPauseMenu()
    // {
    //     EventSystem.current.SetSelectedGameObject(_settingsMenuSecond);
    // }

    public void OpenMenuDialog()
    {
        EventSystem.current.SetSelectedGameObject(_MenuDialogFirst);
    }

    // public void OpenUpsellMenu()
    // {
    //     EventSystem.current.SetSelectedGameObject(_upsellMenuFirst);
    // }

    public void OpenQuitMenu()
    {
        EventSystem.current.SetSelectedGameObject(_quitMenuFirst);
    }

    public void CloseAllMenus()
    {
        EventSystem.current.SetSelectedGameObject(null);
    }
}
