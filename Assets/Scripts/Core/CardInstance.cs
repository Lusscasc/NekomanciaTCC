
using Nekomancia.Data;

namespace Nekomancia.Core
{
    public class CardInstance
    {
        public CardData dados;

        public int hpAtual;
        public int bonusAtkTemporario;

        public bool jaAgiu;
        public bool vulneravel;
        public bool imune;

        // Impede ataques na rodada da invocacao.
        public bool acabouDeSerInvocado;

        public CardInstance(CardData dados)
        {
            this.dados = dados;
            hpAtual = dados.hp;

            jaAgiu = false;
            acabouDeSerInvocado = false;
        }

        public int AtkAtual =>
            dados.atk + bonusAtkTemporario;

        public int DefAtual =>
            vulneravel ? 0 : dados.def;

        public bool EstaViva => hpAtual > 0;

        public void ReceberDano(int dano)
        {
            hpAtual -= dano;

            if (hpAtual < 0)
                hpAtual = 0;
        }

        public void Curar(int quantidade)
        {
            hpAtual += quantidade;

            if (hpAtual > dados.hp)
                hpAtual = dados.hp;
        }

        // Chamado quando o gato entra na arena.
        public void MarcarComoInvocado()
        {
            acabouDeSerInvocado = true;
        }

        // Chamado no inicio do turno do dono.
        public void ResetarInicioDeTurno()
        {
            jaAgiu = false;
            vulneravel = false;
            imune = false;
            bonusAtkTemporario = 0;

            // Na rodada seguinte, pode atacar.
            acabouDeSerInvocado = false;
        }
    }
}
