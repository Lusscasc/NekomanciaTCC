namespace Nekomancia.Data
{
    /// <summary>
    /// Tipos de carta existentes no jogo. Gatos Místicos são sempre gratuitos;
    /// Feitiços e Artefatos têm custo em Mana-Peixe (MP), pago na compra
    /// (Fase de Compra), não ao jogar a carta em campo.
    /// </summary>
    public enum CardType
    {
        GatoMistico,
        Feitico,
        ArtefatoEquipavel,
        ArtefatoDePista
    }

    /// <summary>
    /// Deck de origem da carta. Usado, por exemplo, para calcular o bônus do
    /// Gato-Guerreiro de Erva-dos-Gatos ("+1 ATK se houver outro gato deste
    /// deck em campo").
    /// </summary>
    public enum DeckOrigem
    {
        CultoDaErvaMistica,
        OrdemDaCaixaSolitaria,
        Aleatorio,
        Personalizavel
    }
}
