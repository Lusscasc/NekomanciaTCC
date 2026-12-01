using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Nekomancia.Data;
using Nekomancia.Core;
using Nekomancia.Managers;

namespace Nekomancia.Interface
{
    /// <summary>
    /// TELA PROVISÓRIA: serve para escolher o deck e testar a partida.
    /// Monta os botões e textos por código, então basta colocar este
    /// script no objeto Canvas. Depois será substituída pela interface
    /// de verdade (pistas, cartas, pixel art).
    /// </summary>
    [RequireComponent(typeof(Canvas))]
    public class TelaTesteUI : MonoBehaviour
    {
        [Header("Arraste aqui")]
        public GameManager gameManager;
        public DeckData[] decksDisponiveis;

        private Font fonte;
        private RectTransform painelEscolha;
        private RectTransform painelJogo;
        private Text textoTitulo;
        private Text textoEstado;
        private Button botaoEncerrar;
        private Button[] botoesDePista = new Button[PlayerState.NumeroDePistas];
        private readonly List<GameObject> botoesDaMao = new List<GameObject>();

        private DeckData deckJogador1;
        private bool escolhendoJogador1 = true;
        private CardInstance cartaSelecionada;
        private string mensagem = "";

        private void Start()
        {
            if (gameManager == null || decksDisponiveis == null || decksDisponiveis.Length == 0)
            {
                Debug.LogError("TelaTesteUI: arraste o GameManager e os decks no Inspector.");
                return;
            }

            fonte = Font.CreateDynamicFontFromOSFont("Arial", 28);

            CriarPainelEscolha();
            CriarPainelJogo();

            painelJogo.gameObject.SetActive(false);
            painelEscolha.gameObject.SetActive(true);
            AtualizarTituloEscolha();
        }

        // ---------- Escolha de deck ----------

        private void CriarPainelEscolha()
        {
            painelEscolha = CriarPainel("PainelEscolha");
            textoTitulo = CriarTexto(painelEscolha, "", 48,
                new Vector2(0.1f, 0.8f), new Vector2(0.9f, 0.95f), TextAnchor.MiddleCenter);

            float altura = Mathf.Min(0.15f, 0.55f / decksDisponiveis.Length);

            for (int i = 0; i < decksDisponiveis.Length; i++)
            {
                DeckData deck = decksDisponiveis[i];
                if (deck == null) continue;

                float yMax = 0.75f - i * (altura + 0.03f);
                float yMin = yMax - altura;
                string rotulo = deck.deckName + "  (" + deck.TotalDeCartas() + " cartas)";

                CriarBotao(painelEscolha, rotulo,
                    new Vector2(0.2f, yMin), new Vector2(0.8f, yMax),
                    () => AoEscolherDeck(deck));
            }
        }

        private void AtualizarTituloEscolha()
        {
            if (escolhendoJogador1)
                textoTitulo.text = "Jogador 1, escolha seu deck";
            else
                textoTitulo.text = "Jogador 1: " + deckJogador1.deckName + "\nJogador 2, escolha seu deck";
        }

        private void AoEscolherDeck(DeckData deck)
        {
            if (escolhendoJogador1)
            {
                deckJogador1 = deck;
                escolhendoJogador1 = false;
                AtualizarTituloEscolha();
                return;
            }

            painelEscolha.gameObject.SetActive(false);
            painelJogo.gameObject.SetActive(true);
            mensagem = "";
            cartaSelecionada = null;
            gameManager.IniciarPartida(deckJogador1, deck);
            AtualizarTela();
        }

        // ---------- Tela da partida ----------

        private void CriarPainelJogo()
        {
            painelJogo = CriarPainel("PainelJogo");

            textoEstado = CriarTexto(painelJogo, "", 24,
                new Vector2(0.03f, 0.20f), new Vector2(0.60f, 0.97f), TextAnchor.UpperLeft);

            CriarTexto(painelJogo, "Clique numa carta e depois numa pista:", 24,
                new Vector2(0.63f, 0.88f), new Vector2(0.97f, 0.97f), TextAnchor.LowerLeft);

            // Três botões de pista, lado a lado
            for (int k = 0; k < PlayerState.NumeroDePistas; k++)
            {
                int indice = k;
                float xMin = 0.63f + k * 0.1175f;
                float xMax = xMin + 0.105f;

                botoesDePista[k] = CriarBotao(painelJogo, "Pista " + (k + 1),
                    new Vector2(xMin, 0.22f), new Vector2(xMax, 0.30f),
                    () => AoClicarPista(indice));
            }

            botaoEncerrar = CriarBotao(painelJogo, "Encerrar Turno",
                new Vector2(0.35f, 0.05f), new Vector2(0.65f, 0.17f),
                AoEncerrarTurno);
        }

        private void AoSelecionarCarta(CardInstance carta)
        {
            cartaSelecionada = carta;
            mensagem = "";
            AtualizarTela();
        }

        private void AoClicarPista(int indice)
        {
            if (cartaSelecionada == null)
            {
                mensagem = "Selecione uma carta da mão primeiro.";
            }
            else if (gameManager.JogarGato(cartaSelecionada, indice))
            {
                cartaSelecionada = null;
                mensagem = gameManager.ultimaMensagem;
            }
            else
            {
                mensagem = gameManager.ultimaMensagem;
            }

            AtualizarTela();
        }

        private void AoEncerrarTurno()
        {
            cartaSelecionada = null;
            mensagem = "";
            gameManager.EncerrarTurno();
            AtualizarTela();
        }

        private void AtualizarTela()
        {
            var estado = gameManager.estado;
            if (estado == null) return;

            LimparBotoesDaMao();

            if (estado.vencedor != null)
            {
                textoEstado.text = "FIM DE JOGO!\n\nVencedor: " + estado.vencedor.nome +
                                   " (" + estado.vencedor.nomeDoDeck + ")";
                botaoEncerrar.interactable = false;
                foreach (var b in botoesDePista) b.interactable = false;
                return;
            }

            var atual = estado.JogadorAtual;
            var oponente = estado.Oponente;

            if (cartaSelecionada != null && !atual.mao.Contains(cartaSelecionada))
                cartaSelecionada = null;

            var sb = new StringBuilder();

            sb.AppendLine("TURNO " + estado.numeroDoTurno + "  -  vez de " + atual.nome +
                          " (" + atual.nomeDoDeck + ")");
            sb.AppendLine("Fase: " + estado.fase + "     MP: " + atual.mp + "/" + PlayerState.MpMaximo);
            sb.AppendLine();

            sb.AppendLine("MÃO:");
            foreach (var carta in atual.mao)
                sb.AppendLine("  - " + carta.dados.cardName + " " + DescreverCarta(carta));
            sb.AppendLine("Carta selecionada: " +
                          (cartaSelecionada != null ? cartaSelecionada.dados.cardName : "nenhuma"));
            sb.AppendLine();

            sb.AppendLine("SEU CAMPO:");
            AdicionarPistas(sb, atual);
            sb.AppendLine();

            sb.AppendLine("CAMPO DO OPONENTE (" + oponente.nome + "):");
            AdicionarPistas(sb, oponente);
            sb.AppendLine();

            sb.AppendLine("Seu baralho: " + atual.baralho.Count + " cartas   |   Gatos restantes: " + atual.GatosRestantes());
            sb.AppendLine("Oponente: " + oponente.mao.Count + " na mão, " +
                          oponente.baralho.Count + " no baralho, " + oponente.GatosRestantes() + " gatos restantes");

            if (!string.IsNullOrEmpty(mensagem))
            {
                sb.AppendLine();
                sb.AppendLine(">> " + mensagem);
            }

            textoEstado.text = sb.ToString();

            CriarBotoesDaMao(atual);
        }

        private void CriarBotoesDaMao(PlayerState atual)
        {
            int indice = 0;
            foreach (var carta in atual.mao)
            {
                if (!carta.dados.EhGatoMistico) continue;
                if (indice >= 7) break;

                CardInstance c = carta;
                float yMax = 0.84f - indice * 0.073f;
                float yMin = yMax - 0.065f;
                string rotulo = (c == cartaSelecionada ? "> " : "") + c.dados.cardName;

                var botao = CriarBotao(painelJogo, rotulo,
                    new Vector2(0.63f, yMin), new Vector2(0.97f, yMax),
                    () => AoSelecionarCarta(c));

                botoesDaMao.Add(botao.gameObject);
                indice++;
            }
        }

        private void LimparBotoesDaMao()
        {
            foreach (var go in botoesDaMao) Destroy(go);
            botoesDaMao.Clear();
        }

        private void AdicionarPistas(StringBuilder sb, PlayerState jogador)
        {
            for (int i = 0; i < PlayerState.NumeroDePistas; i++)
            {
                var c = jogador.pistas[i];
                string conteudo = c == null
                    ? "vazia"
                    : c.dados.cardName + " [ATK " + c.AtkAtual + " / DEF " + c.DefAtual + " / HP " + c.hpAtual + "]";
                sb.AppendLine("  Pista " + (i + 1) + ": " + conteudo);
            }
        }

        private string DescreverCarta(CardInstance carta)
        {
            if (carta.dados.EhGatoMistico)
                return "[ATK " + carta.dados.atk + " / DEF " + carta.dados.def + " / HP " + carta.hpAtual + "]";
            return "[custa " + carta.dados.custoCompraMP + " MP]";
        }

        // ---------- Ferramentas para montar a interface por código ----------

        private RectTransform CriarPainel(string nome)
        {
            var go = new GameObject(nome, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(transform, false);

            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            go.GetComponent<Image>().color = new Color(0.12f, 0.06f, 0.22f, 1f);
            return rt;
        }

        private Text CriarTexto(Transform pai, string conteudo, int tamanho,
                                Vector2 ancoraMin, Vector2 ancoraMax, TextAnchor alinhamento)
        {
            var go = new GameObject("Texto", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(pai, false);

            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = ancoraMin;
            rt.anchorMax = ancoraMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var texto = go.GetComponent<Text>();
            texto.font = fonte;
            texto.fontSize = tamanho;
            texto.color = Color.white;
            texto.alignment = alinhamento;
            texto.text = conteudo;
            texto.horizontalOverflow = HorizontalWrapMode.Wrap;
            texto.verticalOverflow = VerticalWrapMode.Overflow;
            return texto;
        }

        private Button CriarBotao(Transform pai, string rotulo,
                                  Vector2 ancoraMin, Vector2 ancoraMax, UnityAction aoClicar)
        {
            var go = new GameObject("Botao_" + rotulo, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(pai, false);

            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = ancoraMin;
            rt.anchorMax = ancoraMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            go.GetComponent<Image>().color = new Color(0.2f, 0.88f, 0.94f, 1f);

            var botao = go.GetComponent<Button>();
            botao.onClick.AddListener(aoClicar);

            var texto = CriarTexto(go.transform, rotulo, 30,
                Vector2.zero, Vector2.one, TextAnchor.MiddleCenter);
            texto.color = new Color(0.1f, 0.05f, 0.14f, 1f);

            return botao;
        }
    }
}