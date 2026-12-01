using System.Collections.Generic;
using UnityEngine;

namespace Nekomancia.Data
{
    /// <summary>
    /// Uma entrada do deck: qual carta, e quantas cópias dela existem no
    /// baralho. A quantidade de cópias ainda é um ponto em aberto no
    /// documento de regras — ajuste aqui livremente, sem precisar mexer
    /// em código.
    /// </summary>
    [System.Serializable]
    public class CardEntry
    {
        public CardData carta;
        [Min(1)] public int copias = 1;
    }

    /// <summary>
    /// Representa um deck completo e pronto pra jogar (ex: "Culto da Erva
    /// Mística"). Crie pelo menu: botão direito em Assets/ScriptableObjects
    /// -> Create -> Nekomancia -> Deck.
    /// </summary>
    [CreateAssetMenu(fileName = "NovoDeck", menuName = "Nekomancia/Deck")]
    public class DeckData : ScriptableObject
    {
        public string deckName;        // ex: "Culto da Erva Mística"
        public DeckOrigem origem;
        public List<CardEntry> cartas = new List<CardEntry>();

        /// <summary>
        /// Soma de todas as cópias de todas as cartas — útil pra conferir
        /// rapidamente o tamanho total do deck no Inspector via código,
        /// sem precisar contar manualmente.
        /// </summary>
        public int TotalDeCartas()
        {
            int total = 0;
            foreach (var entrada in cartas)
                total += entrada.copias;
            return total;
        }
    }
}
