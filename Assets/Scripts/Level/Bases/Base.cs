using UnityEngine;

public class Base : MonoBehaviour
{

    private GameObject builtTurret;


    private void OnMouseDown()
    {
        EventsManager.InvokeBaseSelected(this);
    }

    public void BuildTurret(GameObject turret)
    {
        this.builtTurret = turret;
    }

    public void RemoveTurret()
    {
        this.builtTurret = null;
    }

    public GameObject GetBuiltTurret()
    {
        return builtTurret;
    }


}