using UnityEngine;

public class DemarrageDemmenagement : MonoBehaviour
{
    public int budgetDepart = 300;
    public string nomNiveau = "Niveau3";

    void Awake()
    {
        if (ShoppingState.DemarrerNiveau(nomNiveau, budgetDepart))
        {
            // Nouveau niveau : consigne neuve aussi
            ConsigneDemmenagement.ReinitialiserConsigne();
            Debug.Log("Niveau démarré : budget initialisé à " + budgetDepart);
        }
        else
        {
            Debug.Log("Retour de boutique : budget conservé = " + ShoppingState.budgetRestant);
        }
    }
}