using UnityEngine;
using System.Collections.Generic;

public static class ShoppingState
{
    public static bool shoppingStarted = false;
    public static bool shopAlreadyChosen = false;

    public static int budgetRestant = 0;
    public static int totalDepense = 0;

    public static List<string> categoriesAchetees = new List<string>();
    public static List<int> prixAchetes = new List<int>();

    public static void StartShopping()
    {
        shoppingStarted = true;
        shopAlreadyChosen = false;
    }

    public static void InitialiserBudget(int montant)
    {
        budgetRestant = montant;
        totalDepense = 0;
        prixAchetes.Clear();
    }

    public static bool Acheter(int prix)
    {
        if (prix <= 0) return false;

        if (budgetRestant >= prix)
        {
            budgetRestant -= prix;
            totalDepense += prix;
            prixAchetes.Add(prix);
            Debug.Log("Achat effectué. Budget restant : " + budgetRestant);
            return true;
        }

        return false;
    }

    public static void AjouterCategorie(string categorie)
    {
        if (!categoriesAchetees.Contains(categorie))
            categoriesAchetees.Add(categorie);
    }

    // À appeler quand le niveau est réussi OU échoué
    public static void Reinitialiser()
    {
        shoppingStarted = false;
        shopAlreadyChosen = false;
        budgetRestant = 0;
        totalDepense = 0;
        categoriesAchetees.Clear();
        prixAchetes.Clear();

        ChoixJoueur.choix.Clear();
        ChoixJoueur.boutiquesVisitees.Clear();
        ChoixJoueur.aFaitUnChoix = false;
    }
}