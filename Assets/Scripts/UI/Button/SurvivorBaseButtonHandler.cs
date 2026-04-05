using UnityEngine;
using UnityEngine.SceneManagement;
public class SurvivorBase : MonoBehaviour
{
    public void HandleEnterWareHouse()
    {
        
        Debug.Log("进入仓库");
    }
    public void HandleGoOut()
    {
        SceneManager.LoadScene("MapChoose");
    }
}
