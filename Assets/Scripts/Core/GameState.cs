
using System;
using Nekomancia.Data;

namespace Nekomancia.Core
{
    public enum EtapaRodada
    {
        PreparacaoJogador,
        PreparacaoIA,
        AcaoJogador,
        AcaoIA
    }

    public class GameState
    {
        public PlayerState[] jogadores = new PlayerState[2];

        public int indiceJogadorAtual = 0;

        public int numeroDoTurno = 1;

        public TurnPhase fase = TurnPhase.Compra;

        public EtapaRodada etapaAtual =
            EtapaRodada.PreparacaoJogador;

        public PlayerState vencedor;

        public PlayerState JogadorAtual =>
            jogadores[indiceJogadorAtual];

        public PlayerState Oponente =>
            jogadores[1 - indiceJogadorAtual];

        public GameState(
            string nome1,
            DeckData deck1,
            string nome2,
            DeckData deck2)
        {
            var aleatorio = new Random();

            jogadores[0] = new PlayerState(
                nome1, deck1, aleatorio
            );

            jogadores[1] = new PlayerState(
                nome2, deck2, aleatorio
            );
        }

        public void AvancarEtapa()
        {
            switch (etapaAtual)
            {
                case EtapaRodada.PreparacaoJogador:
                    etapaAtual = EtapaRodada.PreparacaoIA;
                    indiceJogadorAtual = 1;
                    fase = TurnPhase.Principal;
                    break;

                case EtapaRodada.PreparacaoIA:
                    etapaAtual = EtapaRodada.AcaoJogador;
                    indiceJogadorAtual = 0;
                    fase = TurnPhase.Acao;
                    break;

                case EtapaRodada.AcaoJogador:
                    etapaAtual = EtapaRodada.AcaoIA;
                    indiceJogadorAtual = 1;
                    fase = TurnPhase.Acao;
                    break;

                case EtapaRodada.AcaoIA:
                    etapaAtual = EtapaRodada.PreparacaoJogador;
                    indiceJogadorAtual = 0;
                    fase = TurnPhase.Compra;
                    numeroDoTurno++;
                    break;
            }
        }

        public bool VerificarFimDeJogo()
        {
            for (int i = 0; i < jogadores.Length; i++)
            {
                if (jogadores[i].GatosRestantes() == 0)
                {
                    vencedor = jogadores[1 - i];
                    return true;
                }
            }

            return false;
        }
    }
}
