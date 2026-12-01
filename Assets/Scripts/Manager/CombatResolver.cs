
using UnityEngine;
using Nekomancia.Core;

namespace Nekomancia.Managers
{
    public class CombatResolver : MonoBehaviour
    {
        public string ultimaMensagem = "";

        // Permite que gatos recem-invocados
        // ataquem na primeira rodada.
        public bool permitirAtaqueInicial = false;

        public bool Atacar(
            PlayerState atacante,
            PlayerState defensor,
            int indicePista)
        {
            return Atacar(
                atacante,
                defensor,
                indicePista,
                indicePista
            );
        }

        public bool Atacar(
            PlayerState atacante,
            PlayerState defensor,
            int pistaAtacante,
            int pistaAlvo)
        {
            if (atacante == null || defensor == null)
                return Recusar("Jogadores invalidos.");

            if (pistaAtacante < 0 ||
                pistaAtacante >= PlayerState.NumeroDePistas ||
                pistaAlvo < 0 ||
                pistaAlvo >= PlayerState.NumeroDePistas)
            {
                return Recusar("Pista invalida.");
            }

            CardInstance gatoAtacante =
                atacante.pistas[pistaAtacante];

            CardInstance gatoDefensor =
                defensor.pistas[pistaAlvo];

            if (gatoAtacante == null)
                return Recusar("Nao existe gato atacante.");

            if (!gatoAtacante.dados.EhGatoMistico)
                return Recusar("Essa carta nao pode atacar.");

            // Gatos novos so podem atacar imediatamente
            // durante a primeira rodada.
            if (gatoAtacante.acabouDeSerInvocado &&
                !permitirAtaqueInicial)
            {
                return Recusar(
                    "Esse gato so pode atacar na proxima rodada."
                );
            }

            // Cada gato so pode atacar uma vez por rodada.
            if (gatoAtacante.jaAgiu)
            {
                return Recusar(
                    "Esse gato ja atacou nesta rodada."
                );
            }

            if (gatoDefensor == null)
            {
                return Recusar(
                    "Nao existe inimigo na pista escolhida."
                );
            }

            if (gatoDefensor.imune)
            {
                gatoAtacante.jaAgiu = true;

                ultimaMensagem =
                    gatoDefensor.dados.cardName +
                    " ficou imune ao ataque!";

                Debug.Log(ultimaMensagem);
                return true;
            }

            int dano = Mathf.Max(
                1,
                gatoAtacante.AtkAtual -
                gatoDefensor.DefAtual
            );

            gatoDefensor.ReceberDano(dano);

            gatoAtacante.jaAgiu = true;

            ultimaMensagem =
                gatoAtacante.dados.cardName +
                " atacou " +
                gatoDefensor.dados.cardName +
                " causando " +
                dano +
                " de dano.";

            Debug.Log(ultimaMensagem);

            if (!gatoDefensor.EstaViva)
            {
                ultimaMensagem +=
                    " " +
                    gatoDefensor.dados.cardName +
                    " foi derrotado!";

                defensor.EnviarParaCemiterio(
                    gatoDefensor
                );

                Debug.Log(
                    gatoDefensor.dados.cardName +
                    " foi enviado ao cemiterio."
                );
            }

            return true;
        }

        private bool Recusar(string motivo)
        {
            ultimaMensagem = motivo;

            Debug.Log(
                "Ataque recusado: " + motivo
            );

            return false;
        }
    }
}
