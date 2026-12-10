
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

[DefaultExecutionOrder(1000)]
public class ConsigneDemmenagement : MonoBehaviour
{
    public enum Categorie { Meuble, Cuisine, Decoration, Couvert }

    private enum Phase { Consigne, Jeu, Verification }

    [Header("Consigne")]
    public GameObject panneauConsigne;
    public TMP_Text texteConsigne;
    public Button boutonCommencer;

    [Header("Chrono")]
    public GameObject panneauChrono;
    public TMP_Text texteChrono;
    public float dureeChrono = 100f;

    [Header("Vérification")]
    public Button boutonVerifier;
    public string nomSceneReussite = "SceneReussite";
    public string nomSceneEchec = "SceneEchec";

    [Header("Affichage")]
    public float delaiEntreMots = 0.25f;
    public float delaiAvantBouton = 0.5f;

    private static bool consigneValidee = false;
    private static int choixIndex = -1;
    private static bool chronoActifSauvegarde = false;
    private static float tempsRestantSauvegarde = 0f;
    private static readonly List<Categorie> achats = new List<Categorie>();

    private float tempsRestant;
    private bool chronoDemarre = false;
    private bool consigneEnCours = true;
    private bool avertiDesaccord = false;
    private Phase phase = Phase.Consigne;

    private static readonly Categorie[][] combinaisons =
    {
        new[] { Categorie.Meuble, Categorie.Cuisine, Categorie.Decoration },
        new[] { Categorie.Meuble, Categorie.Couvert, Categorie.Cuisine },
        new[] { Categorie.Cuisine, Categorie.Decoration, Categorie.Couvert }
    };

    public static bool AjouterAchat(Categorie categorie)
    {
        if (achats.Count >= 3) return false;
        achats.Add(categorie);
        return true;
    }

    public static int NombreAchats()
    {
        return achats.Count;
    }

    static int NombreChoix()
    {
        int n = achats.Count;
        if (ChoixJoueur.choix != null && ChoixJoueur.choix.Count > n)
            n = ChoixJoueur.choix.Count;
        return n;
    }

    public static void ReinitialiserConsigne()
    {
        consigneValidee = false;
        choixIndex = -1;
        chronoActifSauvegarde = false;
        tempsRestantSauvegarde = 0f;
        achats.Clear();
    }

    void Start()
    {
        if (texteConsigne == null || boutonCommencer == null)
        {
            Debug.LogError("ConsigneDemmenagement mal configuré — Scène : "
                + SceneManager.GetActiveScene().name
                + " | Objet : " + gameObject.name
                + " | Texte Consigne : " + (texteConsigne == null ? "VIDE" : "ok")
                + " | Bouton Commencer : " + (boutonCommencer == null ? "VIDE" : "ok"), this);
            enabled = false;
            return;
        }

        if (panneauChrono == null)
            Debug.LogWarning("Panneau Chrono n'est pas assigné (le texte du chrono sera utilisé seul).");

        if (texteChrono == null)
            Debug.LogWarning("Texte Chrono n'est pas assigné !");

        if (boutonVerifier == null)
            Debug.LogWarning("Bouton Vérifier n'est pas assigné !");

        if (boutonVerifier != null)
        {
            boutonVerifier.gameObject.SetActive(false);
            boutonVerifier.onClick.RemoveAllListeners();
            boutonVerifier.onClick.AddListener(Verifier);
        }

        if (consigneValidee)
        {
            consigneEnCours = false;
            phase = Phase.Jeu;

            boutonCommencer.gameObject.SetActive(false);
            texteConsigne.gameObject.SetActive(false);

            if (panneauConsigne != null)
                panneauConsigne.SetActive(false);

            SetChronoVisible(true);
            tempsRestant = tempsRestantSauvegarde;
            chronoDemarre = chronoActifSauvegarde;
            AfficherChrono();
            return;
        }

        phase = Phase.Consigne;

        SetChronoVisible(false);

        if (panneauConsigne != null)
            panneauConsigne.SetActive(true);

        texteConsigne.gameObject.SetActive(true);
        texteConsigne.text = "";
        boutonCommencer.gameObject.SetActive(false);

        boutonCommencer.onClick.RemoveAllListeners();
        boutonCommencer.onClick.AddListener(Commencer);

        if (choixIndex < 0)
            choixIndex = Random.Range(0, combinaisons.Length);

        string consigne =
            "DÉMÉNAGEMENT\n\n" +
            "Achète la combinaison suivante :\n\n" +
            "• " + TexteCombinaison(choixIndex) + "\n\n" +
            "Attention à ton budget !";

        StartCoroutine(AfficherConsigne(consigne));
    }

    string TexteCombinaison(int index)
    {
        string[] noms = new string[3];

        for (int i = 0; i < 3; i++)
            noms[i] = NomCategorie(combinaisons[index][i]);

        string texte = string.Join(" + ", noms);
        return char.ToUpper(texte[0]) + texte.Substring(1);
    }

    string NomCategorie(Categorie c)
    {
        switch (c)
        {
            case Categorie.Meuble: return "un meuble";
            case Categorie.Cuisine: return "cuisine";
            case Categorie.Decoration: return "décoration";
            case Categorie.Couvert: return "couvert";
            default: return "";
        }
    }

    void SetChronoVisible(bool visible)
    {
        if (panneauChrono != null)
            panneauChrono.SetActive(visible);

        if (texteChrono != null)
            texteChrono.gameObject.SetActive(visible);
    }

    IEnumerator AfficherConsigne(string consigne)
    {
        string[] mots = consigne.Split(' ');
        StringBuilder sb = new StringBuilder();

        for (int i = 0; i < mots.Length; i++)
        {
            sb.Append(mots[i]);

            if (i < mots.Length - 1)
                sb.Append(' ');

            texteConsigne.text = sb.ToString();
            yield return new WaitForSecondsRealtime(delaiEntreMots);
        }

        yield return new WaitForSecondsRealtime(delaiAvantBouton);
        boutonCommencer.gameObject.SetActive(true);
    }

    void ChangerPhase(Phase nouvelle)
    {
        if (phase == nouvelle) return;

        phase = nouvelle;

        Debug.Log("[Souris] Phase : " + phase + " -> " +
            (phase == Phase.Jeu ? "VERROUILLÉE" : "LIBRE"));
    }

    public void Commencer()
    {
        consigneEnCours = false;
        consigneValidee = true;
        StopAllCoroutines();

        boutonCommencer.gameObject.SetActive(false);
        texteConsigne.gameObject.SetActive(false);

        if (panneauConsigne != null)
            panneauConsigne.SetActive(false);

        SetChronoVisible(true);

        tempsRestant = dureeChrono;
        chronoDemarre = true;

        SauvegarderChrono();
        AfficherChrono();

        ChangerPhase(Phase.Jeu);
    }

    void Update()
    {
        if (consigneEnCours)
        {
            phase = Phase.Consigne;
            return;
        }

        bool peutVerifier = chronoDemarre && NombreChoix() >= 3;

        if (boutonVerifier != null &&
            boutonVerifier.gameObject.activeSelf != peutVerifier)
        {
            boutonVerifier.gameObject.SetActive(peutVerifier);
        }

        if (peutVerifier)
            ChangerPhase(Phase.Verification);
        else if (phase != Phase.Verification)
            ChangerPhase(Phase.Jeu);

        if (!avertiDesaccord &&
            ChoixJoueur.choix != null &&
            ChoixJoueur.choix.Count >= 3 &&
            achats.Count < 3)
        {
            avertiDesaccord = true;

            Debug.LogWarning("3 choix enregistrés, mais seulement " + achats.Count
                + " catégorie(s) reconnue(s). Vérifie que 'Categorie' dans AchatObjet est bien : Meuble, Cuisine, Deco, Couvert.");
        }

        if (!chronoDemarre) return;

        tempsRestant -= Time.deltaTime;

        if (tempsRestant <= 0)
        {
            tempsRestant = 0;
            chronoDemarre = false;
            AfficherChrono();
            TerminerScene(false);
            return;
        }

        SauvegarderChrono();
        AfficherChrono();
    }

    // Gestion de la souris avec prise en compte du menu pause
    void LateUpdate()
    {
        PauseMenu menuPause = FindFirstObjectByType<PauseMenu>();

        if (menuPause != null && menuPause.IsPaused)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }

        if (phase == Phase.Jeu)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void Verifier()
    {
        if (!chronoDemarre) return;
        TerminerScene(AchatsCorrespondent());
    }

    bool AchatsCorrespondent()
    {
        if (achats.Count != 3 || choixIndex < 0) return false;

        List<Categorie> cible = new List<Categorie>(combinaisons[choixIndex]);

        foreach (Categorie a in achats)
        {
            if (!cible.Remove(a)) return false;
        }

        return cible.Count == 0;
    }

    void TerminerScene(bool reussite)
    {
        chronoDemarre = false;
        phase = Phase.Verification;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        ReinitialiserConsigne();
        ShoppingState.Reinitialiser();

        SceneManager.LoadScene(reussite ? nomSceneReussite : nomSceneEchec);
    }

    void SauvegarderChrono()
    {
        tempsRestantSauvegarde = tempsRestant;
        chronoActifSauvegarde = chronoDemarre;
    }

    void AfficherChrono()
    {
        if (texteChrono == null) return;

        int minutes = Mathf.FloorToInt(tempsRestant / 60);
        int secondes = Mathf.FloorToInt(tempsRestant % 60);

        texteChrono.text = minutes.ToString("00") + ":" +
                           secondes.ToString("00");
    }
}
