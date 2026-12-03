using UnityEngine;
using System.Collections.Generic;

public static class ShoppingState
{
    public static bool shoppingStarted = false;
    public static bool shopAlreadyChosen = false;

    public static int budgetRestant = 0;
    public static int totalDepense = 0;

    // Nom du niveau dont le budget est déjà initialisé ("" = aucun)
    public static string niveauBudget = "";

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

    // Démarre un niveau avec un budget neuf, UNE SEULE FOIS par niveau.
    // Renvoie true si le niveau vient d'être démarré, false si on revient d'une boutique.
    public static bool DemarrerNiveau(string nomNiveau, int budgetDepart)
    {
        if (niveauBudget == nomNiveau)
            return false;   // déjà démarré : on garde le budget actuel

        Reinitialiser();                 // efface tout ce qui reste des niveaux précédents
        niveauBudget = nomNiveau;
        InitialiserBudget(budgetDepart);
        StartShopping();
        return true;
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
        niveauBudget = "";
        categoriesAchetees.Clear();
        prixAchetes.Clear();

        ChoixJoueur.choix.Clear();
        ChoixJoueur.boutiquesVisitees.Clear();
        ChoixJoueur.aFaitUnChoix = false;

        MorceauAffiche.ViderNiveau3();   // efface les images du niveau 3
    }
}