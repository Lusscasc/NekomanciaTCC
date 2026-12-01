using UnityEngine;

namespace Nekomancia.Data
{
    /// <summary>
    /// Representa os dados fixos de uma carta (o "molde"). Uma partida em
    /// andamento usa instâncias de CardInstance (classe à parte) que
    /// referenciam este ScriptableObject e guardam o estado mutável (HP
    /// atual, se já agiu no turno, se está vulnerável, etc.).
    ///
    /// Crie uma carta pelo menu: botão direito na pasta Assets/ScriptableObjects
    /// -> Create -> Nekomancia -> Carta.
    /// </summary>
    [CreateAssetMenu(fileName = "NovaCarta", menuName = "Nekomancia/Carta")]
    public class CardData : ScriptableObject
    {
        [Header("Identificação")]
        public string cardId;              // ex: "guerreiro_erva" — usado em efeitos especiais no código
        public string cardName;            // ex: "Gato-Guerreiro de Erva-dos-Gatos"
        [TextArea(2, 4)]
        public string efeitoDescricao;     // texto exibido na carta, lido pelo jogador

        [Header("Classificação")]
        public CardType tipo;
        public DeckOrigem deckOrigem;

        [Header("Atributos de combate")]
        [Tooltip("Gatos Místicos usam ATK/DEF/HP. Feitiços e Artefatos deixam zerado.")]
        public int atk;
        public int def;
        public int hp;

        [Header("Custo")]
        [Tooltip("Gatos Místicos: sempre 0 (são gratuitos). Feitiços/Artefatos: custo em MP pago na Fase de Compra.")]
        public int custoCompraMP;

        [Header("Visual")]
        public Sprite arte;

        public bool EhGatoMistico => tipo == CardType.GatoMistico;
    }
}
