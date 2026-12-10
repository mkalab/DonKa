using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.InputSystem;

namespace DonKa
{
    [DisallowMultipleComponent]
    public class SceneNavigationHotkeys : MonoBehaviour
{
    [SerializeField] private SceneNavigationButton backButton;
    [SerializeField] private SceneNavigationButton nextButton;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow) && backButton != null) backButton.TryNavigate();
        if (Input.GetKeyDown(KeyCode.RightArrow) && nextButton != null) nextButton.TryNavigate();
    }
}
}