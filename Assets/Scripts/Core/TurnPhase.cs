namespace Nekomancia.Core
{
    /// <summary>
    /// Fases de um turno. Ter isso como um valor real (e não só um texto na
    /// tela) permite que a interface mostre a fase atual de forma clara —
    /// o protótipo web misturava "Principal/Ação" num rótulo só, o que
    /// confundiu um dos testadores.
    /// </summary>
    public enum TurnPhase
    {
        Compra,
        Principal,
        Acao,
        Fim
    }
}
