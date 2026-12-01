
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Nekomancia.Data;
using Nekomancia.Core;

namespace Nekomancia.Managers
{
    public class GameManager : MonoBehaviour
    {
        public GameState estado;
        public string ultimaMensagem = "";

        private const int MaoInicial = 3;

        [Header("Configuracao da IA")]
        public float tempoEsperaIA = 1.5f;

        [Header("Sistema de Combate")]
        public CombatResolver combatResolver;

        private bool iaJogando = false;

        public void IniciarPartida(
            DeckData deckJogador1,
            DeckData deckJogador2)
        {
            if (deckJogador1 == null || deckJogador2 == null)
            {
                Debug.LogError(
                    "IniciarPartida recebeu um deck vazio."
                );
                return;
            }

            StopAllCoroutines();
            iaJogando = false;

            estado = new GameState(
                "Jogador 1",
                deckJogador1,
                "Jogador 2",
                deckJogador2
            );

            foreach (var jogador in estado.jogadores)
            {
                for (int i = 0; i < MaoInicial; i++)
                {
                    jogador.ComprarCarta();
                }

                jogador.GarantirGatoNaMaoInicial();
            }

            Debug.Log(
                "Partida iniciada: " +
                estado.jogadores[0].nomeDoDeck +
                " vs " +
                estado.jogadores[1].nomeDoDeck
            );

            IniciarPreparacao();
        }

        private void IniciarPreparacao()
        {
            if (estado == null || estado.vencedor != null)
                return;

            var jogador = estado.JogadorAtual;

            // NOVO: libera ataques imediatos
            // somente na primeira rodada.
            if (combatResolver != null)
            {
                combatResolver.permitirAtaqueInicial =
                    estado.numeroDoTurno == 1;
            }

            estado.fase = TurnPhase.Compra;

            jogador.ResetarCartasDoInicioDeTurno();
            jogador.GanharMpDoTurno();

            var carta = jogador.ComprarCarta();

            string nomeCarta = carta != null
                ? carta.dados.cardName
                : "nenhuma";

            Debug.Log(
                "Rodada " + estado.numeroDoTurno +
                " | Preparacao de " + jogador.nome +
                " | MP: " + jogador.mp +
                " | Comprou: " + nomeCarta
            );

            estado.fase = TurnPhase.Principal;
        }

        public void AvancarFase()
        {
            if (estado == null || estado.vencedor != null)
                return;

            if (iaJogando || estado.indiceJogadorAtual != 0)
            {
                Debug.Log("Aguarde a IA terminar.");
                return;
            }

            if (estado.etapaAtual ==
                EtapaRodada.PreparacaoJogador)
            {
                estado.AvancarEtapa();

                Debug.Log("Preparacao da IA iniciada.");

                StartCoroutine(ExecutarPreparacaoIA());
                return;
            }

            if (estado.etapaAtual ==
                EtapaRodada.AcaoJogador)
            {
                estado.AvancarEtapa();

                Debug.Log("Acao da IA iniciada.");

                StartCoroutine(ExecutarAcaoIA());
            }
        }

        private IEnumerator ExecutarPreparacaoIA()
        {
            iaJogando = true;

            IniciarPreparacao();

            yield return new WaitForSeconds(tempoEsperaIA);

            if (estado == null || estado.vencedor != null)
            {
                iaJogando = false;
                yield break;
            }

            TentarInvocarGatoIA();

            yield return new WaitForSeconds(tempoEsperaIA);

            estado.AvancarEtapa();

            iaJogando = false;

            ultimaMensagem = "Sua Fase de Acao comecou!";

            Debug.Log(ultimaMensagem);
        }

        private IEnumerator ExecutarAcaoIA()
        {
            iaJogando = true;

            if (combatResolver != null)
            {
                for (int i = 0;
                     i < PlayerState.NumeroDePistas;
                     i++)
                {
                    if (estado == null ||
                        estado.vencedor != null)
                        break;

                    var gatoIA =
                        estado.jogadores[1].pistas[i];

                    if (gatoIA == null ||
                        gatoIA.jaAgiu ||
                        (gatoIA.acabouDeSerInvocado &&
                         !combatResolver.permitirAtaqueInicial))
                    {
                        continue;
                    }

                    int pistaAlvo = -1;

                    for (int j = 0;
                         j < PlayerState.NumeroDePistas;
                         j++)
                    {
                        if (estado.jogadores[0].pistas[j] != null)
                        {
                            pistaAlvo = j;
                            break;
                        }
                    }

                    if (pistaAlvo == -1)
                        break;

                    yield return new WaitForSeconds(tempoEsperaIA);

                    if (estado == null ||
                        estado.vencedor != null)
                        break;

                    bool sucesso = combatResolver.Atacar(
                        estado.jogadores[1],
                        estado.jogadores[0],
                        i,
                        pistaAlvo
                    );

                    if (sucesso)
                    {
                        ultimaMensagem =
                            combatResolver.ultimaMensagem;

                        if (VerificarVitoria())
                            break;
                    }
                }
            }
            else
            {
                Debug.LogWarning(
                    "CombatResolver nao configurado."
                );
            }

            yield return new WaitForSeconds(tempoEsperaIA);

            if (estado == null || estado.vencedor != null)
            {
                iaJogando = false;
                yield break;
            }

            estado.AvancarEtapa();

            iaJogando = false;

            IniciarPreparacao();

            Debug.Log("Nova rodada iniciada!");
        }

        private void TentarInvocarGatoIA()
        {
            if (estado == null || estado.vencedor != null)
                return;

            var jogador = estado.JogadorAtual;

            List<CardInstance> gatosDisponiveis =
                new List<CardInstance>();

            foreach (CardInstance carta in jogador.mao)
            {
                if (carta != null &&
                    carta.dados.EhGatoMistico)
                {
                    gatosDisponiveis.Add(carta);
                }
            }

            if (gatosDisponiveis.Count == 0)
            {
                Debug.Log(
                    "IA: nenhum Gato Mistico na mao."
                );
                return;
            }

            int gatosInvocados = 0;

            foreach (CardInstance gato in gatosDisponiveis)
            {
                int pistaLivre = -1;

                for (int i = 0;
                     i < PlayerState.NumeroDePistas;
                     i++)
                {
                    if (jogador.PistaEstaLivre(i))
                    {
                        pistaLivre = i;
                        break;
                    }
                }

                if (pistaLivre == -1)
                {
                    Debug.Log(
                        "IA: todas as pistas ocupadas."
                    );
                    break;
                }

                bool sucesso = JogarGato(
                    gato,
                    pistaLivre
                );

                if (sucesso)
                    gatosInvocados++;
            }

            Debug.Log(
                "IA invocou " +
                gatosInvocados +
                " gato(s) nesta preparacao."
            );
        }

        public void AtacarGato(
            int pistaAtacante,
            int pistaAlvo)
        {
            if (estado == null || estado.vencedor != null)
                return;

            if (estado.etapaAtual !=
                EtapaRodada.AcaoJogador)
            {
                Debug.Log(
                    "Nao estamos na sua Fase de Acao."
                );
                return;
            }

            if (combatResolver == null)
            {
                Debug.LogError(
                    "CombatResolver nao configurado!"
                );
                return;
            }

            bool sucesso = combatResolver.Atacar(
                estado.jogadores[0],
                estado.jogadores[1],
                pistaAtacante,
                pistaAlvo
            );

            if (sucesso)
            {
                ultimaMensagem =
                    combatResolver.ultimaMensagem;

                VerificarVitoria();
            }
        }

        public void AtacarPista1()
        {
            AtacarGato(0, 0);
        }

        public void AtacarPista2()
        {
            AtacarGato(1, 1);
        }

        public void AtacarPista3()
        {
            AtacarGato(2, 2);
        }

        private bool VerificarVitoria()
        {
            if (estado == null || estado.vencedor != null)
            {
                return estado != null &&
                       estado.vencedor != null;
            }

            if (estado.VerificarFimDeJogo())
            {
                ultimaMensagem =
                    "FIM DE JOGO! Vencedor: " +
                    estado.vencedor.nome;

                Debug.Log(ultimaMensagem);

                return true;
            }

            return false;
        }

        public bool JogarGato(
            CardInstance carta,
            int indicePista)
        {
            if (estado == null || estado.vencedor != null)
            {
                return Recusar(
                    "Partida nao esta em andamento."
                );
            }

            if (estado.fase != TurnPhase.Principal)
            {
                return Recusar(
                    "Invocacao apenas na preparacao."
                );
            }

            var jogador = estado.JogadorAtual;

            if (carta == null ||
                !jogador.mao.Contains(carta))
            {
                return Recusar(
                    "Carta nao esta na mao."
                );
            }

            if (!carta.dados.EhGatoMistico)
            {
                return Recusar(
                    "Apenas Gatos Misticos podem ser invocados."
                );
            }

            if (indicePista < 0 ||
                indicePista >= PlayerState.NumeroDePistas)
            {
                return Recusar("Pista invalida.");
            }

            if (!jogador.PistaEstaLivre(indicePista))
            {
                return Recusar("Pista ocupada.");
            }

            jogador.ColocarNaPista(carta, indicePista);

            carta.MarcarComoInvocado();

            ultimaMensagem =
                carta.dados.cardName +
                " entrou na pista " +
                (indicePista + 1);

            Debug.Log(
                jogador.nome + ": " +
                ultimaMensagem
            );

            return true;
        }

        public void EncerrarTurno()
        {
            AvancarFase();
        }

        private bool Recusar(string motivo)
        {
            ultimaMensagem = motivo;

            Debug.Log(
                "Jogada recusada: " + motivo
            );

            return false;
        }
    }
}
