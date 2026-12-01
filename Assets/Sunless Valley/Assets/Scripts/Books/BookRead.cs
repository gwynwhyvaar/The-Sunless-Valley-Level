using UnityEngine;

public class BookRead : MonoBehaviour
{
    [SerializeField] GameObject _book;

    public void ShowBookPage()
    {
        Debug.Log($"Showing book page ... for : {this.gameObject.name}");
        if (_book == null)
        {
            return;
        }
        _book.SetActive(true);
        Debug.Log($"Enabled {_book.name}");
    }
    public void CloseBookPage()
    {
        if (_book == null)
        {
            return;
        }
        // disable it ..
        _book.SetActive(false);

        Debug.Log("Closing book page ...");
    }
}
