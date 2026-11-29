using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class BoutonAcheter : MonoBehaviour
{
    [Header("Références")]
    public SelectCharacter selecteur;   // script SelectCharacter
    public Button bouton;               // bouton "Acheter"
    public BudgetUI budgetUI;           // optionnel : pour rafraîchir l'affichage

    [Header("Prix de l'objet")]
    [Tooltip("Cherche automatiquement l'AchatObjet actif (affiché) dans la scène")]
    public bool detecterAutomatiquement = true;
    [Tooltip("Utilisé seulement si aucun objet actif n'est trouvé")]
    public AchatObjet objet;

    [Header("Message (optionnel)")]
    public TMP_Text texteMessage;
    public string messageBudgetInsuffisant = "Pas assez d'argent !";

    [Header("Scène")]
    public string nomSceneRetour = "ScenePrincipale"; // nom exact de la scène

    private bool achatEffectue = false;

    void Start()
    {
        if (texteMessage != null) texteMessage.text = "";

        if (bouton != null)
        {
            bouton.onClick.RemoveListener(Acheter);
            bouton.onClick.AddListener(Acheter);
        }

        if (budgetUI != null) budgetUI.AfficherBudget();
    }

    void Update()
    {
        // Chrono fini pendant qu'on est dans la boutique : retour à la ville, qui gère la suite
        if (DialogueAleatoire.ChronoFini)
            SceneManager.LoadScene(nomSceneRetour);
    }

    // Trouve l'AchatObjet de l'objet actuellement affiché
    AchatObjet TrouverObjetAffiche()
    {
        if (detecterAutomatiquement)
        {
            AchatObjet[] tous = FindObjectsByType<AchatObjet>(FindObjectsInactive.Exclude);
            AchatObjet trouve = null;
            int nombreActifs = 0;

            foreach (AchatObjet o in tous)
            {
                if (o != null && o.gameObject.activeInHierarchy && o.prix > 0)
                {
                    if (trouve == null) trouve = o;
                    nombreActifs++;
                }
            }

            if (nombreActifs > 1)
                Debug.LogWarning(nombreActifs + " objets sont affichés en même temps : le prix pris est celui de '"
                                 + trouve.name + "'. Vérifie que SelectCharacter cache les autres.");

            if (trouve != null) return trouve;
        }

        return objet;
    }

    public void Acheter()
    {
        if (achatEffectue) return;   // évite un double clic

        if (selecteur == null)
        {
            Debug.LogError("Le SelectCharacter n'est pas assigné !");
            return;
        }

        AchatObjet cible = TrouverObjetAffiche();

        if (cible == null)
        {
            Debug.LogError("Aucun AchatObjet trouvé ! Ajoute le script AchatObjet sur chaque objet de la boutique.");
            return;
        }

        if (cible.prix <= 0)
        {
            Debug.LogError("Le prix de '" + cible.name + "' est à 0 ! Mets un prix dans son AchatObjet.", cible);
            return;
        }

        // 1) Retirer le prix du budget (mémorisé dans ShoppingState, donc entre les scènes)
        if (!ShoppingState.Acheter(cible.prix))
        {
            if (texteMessage != null) texteMessage.text = messageBudgetInsuffisant;
            Debug.Log("Pas assez d'argent ! Prix : " + cible.prix + " / Budget : " + ShoppingState.budgetRestant);
            return;   // on reste dans la boutique
        }
        achatEffectue = true;

        // 2) Mémoriser la catégorie achetée
        string categorie = string.IsNullOrEmpty(cible.categorie)
            ? selecteur.CategorieActuelle.ToString()
            : cible.categorie;
        ShoppingState.AjouterCategorie(categorie);

        // Lien avec le bouton Vérifier de ConsigneDemmenagement ("Deco" = Decoration)
        string nomEnum = categorie == "Deco" ? "Decoration" : categorie;
        if (System.Enum.TryParse(nomEnum, out ConsigneDemmenagement.Categorie c))
            ConsigneDemmenagement.AjouterAchat(c);

        // 3) Même enregistrement que BoutonSelectionner
        ChoixJoueur.categorieChoisie = selecteur.CategorieActuelle;
        ChoixJoueur.aFaitUnChoix = true;

        if (ChoixJoueur.choix.Count < 3)
            ChoixJoueur.choix.Add(selecteur.CategorieActuelle);

        // Cette boutique ne pourra plus être utilisée
        ChoixJoueur.boutiquesVisitees.Add(SceneManager.GetActiveScene().name);

        if (budgetUI != null) budgetUI.AfficherBudget();

        Debug.Log("Acheté : " + categorie + " (" + cible.prix + " $). Budget restant : " + ShoppingState.budgetRestant);

        // 4) Retour à la scène principale
        SceneManager.LoadScene(nomSceneRetour);
    }
}