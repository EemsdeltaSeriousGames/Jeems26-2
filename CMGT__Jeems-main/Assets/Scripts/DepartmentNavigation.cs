
using UnityEngine;

public class DepartmentNavigation : MonoBehaviour
{
    [Header("Page References")]
    [SerializeField] private GameObject organogramUI;
    [SerializeField] private GameObject departmentInfoPage;

    private void Start()
    {
        // Start on the organogram page.
        organogramUI.SetActive(true);
        departmentInfoPage.SetActive(false);
    }

    public void OpenDepartment()
    {
        // Show the information page above other Canvas elements.
        departmentInfoPage.SetActive(true);
        departmentInfoPage.transform.SetAsLastSibling();

        // Hide the organogram.
        organogramUI.SetActive(false);
    }

    public void ReturnToOrganogram()
    {
        // Show the organogram again.
        organogramUI.SetActive(true);
        organogramUI.transform.SetAsLastSibling();

        // Hide the information page.
        departmentInfoPage.SetActive(false);
    }
}
