
using System;
using System.Collections.Generic;
using Nekomancia.Data;

namespace Nekomancia.Core
{
    public class PlayerState
    {
        public const int NumeroDePistas = 3;
        public const int MpMaximo = 7;

        public string nome;
        public string nomeDoDeck;

        public List<CardInstance> baralho = new List<CardInstance>();
        public List<CardInstance> mao = new List<CardInstance>();
        public CardInstance[] pistas = new CardInstance[NumeroDePistas];
        public List<CardInstance> cemiterio = new List<CardInstance>();
        public int mp;

        public PlayerState(string nome, DeckData deck, Random aleatorio)
        {
            this.nome = nome;
            nomeDoDeck = deck.deckName;

            foreach (var entrada in deck.cartas)
            {
                for (int i = 0; i < entrada.copias; i++)
                {
                    baralho.Add(new CardInstance(entrada.carta));
                }
            }

            Embaralhar(aleatorio);
        }

        private void Embaralhar(Random aleatorio)
        {
            for (int i = baralho.Count - 1; i > 0; i--)
            {
                int j = aleatorio.Next(i + 1);

                var temp = baralho[i];
                baralho[i] = baralho[j];
                baralho[j] = temp;
            }
        }

        public CardInstance ComprarCarta()
        {
            if (baralho.Count == 0)
                return null;

            var carta = baralho[0];

            baralho.RemoveAt(0);
            mao.Add(carta);

            return carta;
        }

        // NOVO: garante pelo menos um Gato Mistico
        // na mao inicial do jogador.
        public void GarantirGatoNaMaoInicial()
        {
            // Se ja existe um gato na mao,
            // nao precisamos modificar nada.
            foreach (var carta in mao)
            {
                if (carta.dados.EhGatoMistico)
                {
                    return;
                }
            }

            // Procura o primeiro gato disponivel no baralho.
            for (int i = 0; i < baralho.Count; i++)
            {
                if (baralho[i].dados.EhGatoMistico)
                {
                    CardInstance gato = baralho[i];

                    // Retira o gato do baralho.
                    baralho.RemoveAt(i);

                    // Devolve a ultima carta da mao
                    // para o baralho.
                    if (mao.Count > 0)
                    {
                        CardInstance cartaDevolvida =
                            mao[mao.Count - 1];

                        mao.RemoveAt(mao.Count - 1);

                        // Coloca a carta devolvida no final
                        // para preservar o restante da ordem.
                        baralho.Add(cartaDevolvida);
                    }

                    // Adiciona o gato a mao.
                    mao.Add(gato);

                    UnityEngine.Debug.Log(
                        "Gato garantido na mao inicial: " +
                        gato.dados.cardName
                    );

                    return;
                }
            }

            UnityEngine.Debug.LogWarning(
                "Nao foi possivel garantir um gato: " +
                "nenhum Gato Mistico disponivel no baralho."
            );
        }

        public bool PistaEstaLivre(int indice)
        {
            return pistas[indice] == null;
        }

        public void ColocarNaPista(CardInstance carta, int indice)
        {
            mao.Remove(carta);
            pistas[indice] = carta;
        }

        public void EnviarParaCemiterio(CardInstance carta)
        {
            for (int i = 0; i < pistas.Length; i++)
            {
                if (pistas[i] == carta)
                {
                    pistas[i] = null;
                }
            }

            cemiterio.Add(carta);
        }

        public int GatosRestantes()
        {
            int total = 0;

            foreach (var c in baralho)
                if (c.dados.EhGatoMistico)
                    total++;

            foreach (var c in mao)
                if (c.dados.EhGatoMistico)
                    total++;

            foreach (var c in pistas)
                if (c != null && c.dados.EhGatoMistico)
                    total++;

            return total;
        }

        public void GanharMpDoTurno()
        {
            if (mp < MpMaximo)
                mp++;
        }

        public void ResetarCartasDoInicioDeTurno()
        {
            foreach (var c in pistas)
            {
                if (c != null)
                {
                    c.ResetarInicioDeTurno();
                }
            }
        }
    }
}
