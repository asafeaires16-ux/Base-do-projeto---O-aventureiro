using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instancia { private set; get; }

    [SerializeField] private int orbesColetadas = 0;
    [SerializeField] private int tinta = 0;
    [SerializeField] private List<Fase> fases;
    [SerializeField] private GameObject esqueletoPrefab;

    [Header("INTERFACE")]
    [SerializeField] private Text orbesText;
    [SerializeField] private Text tintaText;
    [SerializeField] private GameObject menu;
    [SerializeField] private GameObject menuOpcoes;
    [SerializeField] private GameObject fimDeJogo;
    [SerializeField] private GameObject painelDialogo;
    [SerializeField] private Text dialogoNome;
    [SerializeField] private Text dialogoFala;
    [SerializeField] private Dropdown dificuldade;

    [Header("Audios")]
    [SerializeField] private AudioSource trilha;
    [SerializeField] private Slider volumeMusica;
    [SerializeField] private AudioSource somOrbe;
    [SerializeField] private Slider volumeSFX;
    [SerializeField] private AudioClip clipeTinta;
    [SerializeField] private AudioClip clipePonte;
    [SerializeField] private AudioClip clipeGolpe;
    [SerializeField] private AudioClip clipeSombra;

    public int fase_atual = 0;

    private bool jogoIniciado;
    private bool iniciarAoCarregar;
    private float multiplicadorDificuldade = 1f;

    public bool JogoAtivo { get; private set; }

    public bool MetaAtingida
    {
        get { return fases != null && fase_atual < fases.Count && orbesColetadas >= fases[fase_atual].meta; }
    }

    void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        instancia = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += AoCarregarCena;
    }

    void OnDestroy()
    {
        if (instancia == this)
        {
            SceneManager.sceneLoaded -= AoCarregarCena;
            instancia = null;
        }
    }

    void Start()
    {
        if (instancia != this) return;
        menuOpcoes.SetActive(false);
        if (painelDialogo != null) painelDialogo.SetActive(false);
        if (fimDeJogo != null) fimDeJogo.SetActive(false);
        if (dificuldade != null)
        {
            dificuldade.onValueChanged.AddListener(MudarDificuldade);
            MudarDificuldade(dificuldade.value);
        }
        if (trilha != null && volumeMusica != null) volumeMusica.value = trilha.volume;
        if (somOrbe != null && volumeSFX != null) volumeSFX.value = somOrbe.volume;
        AtualizarTextos();
    }

    void AtualizarTextos()
    {
        if (fases == null || fase_atual >= fases.Count) return;
        if (orbesText != null) orbesText.text = orbesColetadas + "/" + fases[fase_atual].meta;
        if (tintaText != null) tintaText.text = tinta.ToString();
    }

    void MudarDificuldade(int indice)
    {
        switch (indice)
        {
            case 0: multiplicadorDificuldade = 0.7f; break;
            case 2: multiplicadorDificuldade = 1.35f; break;
            default: multiplicadorDificuldade = 1f; break;
        }
    }

    public void VolumeMusica()
    {
        if (trilha != null && volumeMusica != null) trilha.volume = volumeMusica.value;
    }

    public void VolumeSFX()
    {
        if (somOrbe != null && volumeSFX != null) somOrbe.volume = volumeSFX.value;
    }

    void TocarSom(AudioClip clipe)
    {
        if (somOrbe != null && clipe != null) somOrbe.PlayOneShot(clipe);
    }

    public void ColetarOrbe()
    {
        orbesColetadas++;
        AtualizarTextos();
        if (somOrbe != null && somOrbe.clip != null) somOrbe.PlayOneShot(somOrbe.clip);
        if (MetaAtingida && orbesColetadas == fases[fase_atual].meta)
        {
            MostrarDialogo("Lampião", "O portal despertou! Corra para o brilho.", 3.5f);
        }
    }

    public void ColetarTinta()
    {
        tinta++;
        AtualizarTextos();
        TocarSom(clipeTinta);
    }

    public bool GastarTinta()
    {
        if (tinta <= 0) return false;
        tinta--;
        AtualizarTextos();
        return true;
    }

    public void TocarPonte()
    {
        TocarSom(clipePonte);
    }

    public void TocarGolpe()
    {
        TocarSom(clipeGolpe);
    }

    public void TocarSombra()
    {
        TocarSom(clipeSombra);
    }

    public void MostrarDialogo(string nome, string fala, float tempo = 0f)
    {
        if (painelDialogo == null) return;
        CancelInvoke("EsconderDialogo");
        if (dialogoNome != null) dialogoNome.text = nome;
        if (dialogoFala != null) dialogoFala.text = fala;
        painelDialogo.SetActive(true);
        if (tempo > 0f) Invoke("EsconderDialogo", tempo);
    }

    public void EsconderDialogo()
    {
        if (painelDialogo != null) painelDialogo.SetActive(false);
    }

    public void TrocarFase()
    {
        if (!JogoAtivo || fases == null || fase_atual >= fases.Count) return;
        if (!MetaAtingida)
        {
            MostrarDialogo("Lampião", "Ainda restam sombras por aqui. Junte todas as orbes.", 3f);
            return;
        }
        CancelInvoke();
        EsconderDialogo();
        JogoAtivo = false;
        fase_atual++;
        orbesColetadas = 0;
        tinta = 0;
        if (fase_atual >= fases.Count)
        {
            fimDeJogo.SetActive(true);
            return;
        }
        AtualizarTextos();
        iniciarAoCarregar = true;
        SceneManager.LoadScene(fases[fase_atual].nome);
    }

    public void VoltarParaMenu()
    {
        CancelInvoke();
        EsconderDialogo();
        bool recarregar = jogoIniciado || fase_atual != 0;
        JogoAtivo = false;
        jogoIniciado = false;
        iniciarAoCarregar = false;
        orbesColetadas = 0;
        tinta = 0;
        fase_atual = 0;
        menu.SetActive(true);
        menuOpcoes.SetActive(false);
        if (fimDeJogo != null) fimDeJogo.SetActive(false);
        AtualizarTextos();
        if (recarregar) SceneManager.LoadScene(fases[0].nome);
    }

    public void Sair()
    {
        Debug.Log("Encerrando jogo...");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void MenuOpcoes()
    {
        menuOpcoes.SetActive(!menuOpcoes.activeSelf);
    }

    public void InciarJogo()
    {
        menu.SetActive(false);
        menuOpcoes.SetActive(false);
        jogoIniciado = true;
        IniciarFase();
    }

    void AoCarregarCena(Scene cena, LoadSceneMode modo)
    {
        if (instancia != this || !iniciarAoCarregar) return;
        iniciarAoCarregar = false;
        IniciarFase();
    }

    void IniciarFase()
    {
        if (fase_atual >= fases.Count) return;
        JogoAtivo = true;
        AtualizarTextos();
        ColocarEsqueletos();
        MostrarDialogo("Lampião", fases[fase_atual].falaInicial, 5f);
    }

    void ColocarEsqueletos()
    {
        if (esqueletoPrefab == null) return;
        Fase fase = fases[fase_atual];
        GameObject jogador = GameObject.FindWithTag("Player");
        for (int i = 0; i < fase.meta; i++)
        {
            Vector3 posicao;
            if (fase.pontos != null && i < fase.pontos.Length)
            {
                posicao = fase.pontos[i];
            }
            else
            {
                posicao = SortearPosicao(fase, jogador);
            }
            GameObject criado = Instantiate(esqueletoPrefab, posicao, Quaternion.identity);
            Esqueleto esqueleto = criado.GetComponent<Esqueleto>();
            if (esqueleto != null) esqueleto.AjustarVelocidade(multiplicadorDificuldade);
        }
    }

    Vector3 SortearPosicao(Fase fase, GameObject jogador)
    {
        Vector3 posicao = Vector3.zero;
        for (int tentativa = 0; tentativa < 12; tentativa++)
        {
            float x = Random.Range(fase.spawnMin.x, fase.spawnMax.x);
            float y = Random.Range(fase.spawnMin.y, fase.spawnMax.y);
            posicao = new Vector3(x, y, 0f);
            if (jogador == null || Vector2.Distance(posicao, jogador.transform.position) > 2.5f) break;
        }
        return posicao;
    }
}
