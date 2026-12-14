using System.Collections;
using UnityEngine;

public class EcilaDialog : PlayerCollisionObject
{
    public DialogData dialogo;
    public DialogData dialogo2;
    public GameObject door;
    public int keysCollected = 0;
    private bool dialogLido = false;
    private bool dialog1tocado = false;
    public static EcilaDialog ecilaDialog;

    // -------------- Default Methods --------------

    private void Start()
    {
        ecilaDialog = this;
        MusicManager.instance.ChangeMusic(11);
    }
    public static void SetDialog(bool set)
    {
        ecilaDialog.dialogLido = set;
    }
    protected override void OnPlayerTriggerEnter(GameObject player)
    {
        if (dialogLido)
            return;

        dialogLido = true;
        if (keysCollected <= 5)
        {
            DialogManager.Instance.IniciarDialogo(dialogo);
            door.SetActive(true);
            dialog1tocado = true;
        }
        else if(!dialog1tocado)
        {
            DialogManager.Instance.IniciarDialogo(dialogo);
            door.SetActive(true);
            SetDialog(false);
            dialog1tocado = true;
        }
        else
        {
            DialogManager.Instance.IniciarDialogo(dialogo2);
            GameManager.Instance.IncreaseLife();
            GameManager.Instance.lifeEnchanced = true;
        }
    }
}
