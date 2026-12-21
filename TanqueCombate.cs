namespace batalhaTanque
{
    // Parte da Keila: combate (mesma classe Tanque, graças ao "partial")
    partial class Tanque
    {
        public const int TEMPO_RECARGA = 40;   // em ticks do Timer: 40 x 20 ms = 0,8 s
        private int recarga = 0;               // ticks que faltam para poder disparar

        public bool PodeDisparar { get { return Vivo && recarga == 0; } }

        public void iniciaRecarga()
        {
            recarga = TEMPO_RECARGA;
        }

        // Chamado pela Arena uma vez em cada tick
        public void atualizaRecarga()
        {
            if (recarga > 0) recarga--;
        }

        // ----- Danos e recuperação de massa (K5) -----

        public const float LIMIAR_FUGA = 0.25f;            // abaixo de 25% da massa deve fugir
        public const int ESPERA_RECUPERACAO = 100;         // 100 ticks = 2 s sem ser atingido
        public const float RECUPERACAO_POR_TICK = 0.0002f; // 0,02% por tick = 1% da massa por segundo

        private int tempoSemDano = 0;                      // ticks desde o último tiro recebido

        // A Dayse usa isto para decidir quando o tanque foge
        public bool QuaseDestruido { get { return Massa < MassaMax * LIMIAR_FUGA; } }

        // Critério de dano: cada tiro retira  poder × 10 / (10 + resistência)  % da massa máxima.
        // Um tanque mais pesado (mais resistência) perde menos massa por tiro.
        public void recebeDano(int poderAtacante)
        {
            float percentagem = poderAtacante * 10f / (10f + Param.Resistencia);
            Massa -= MassaMax * percentagem / 100f;
            tempoSemDano = 0;

            if (Massa <= 0)
            {
                Massa = 0;
                Vivo = false;          // a Arena retira-o do cenário
            }
        }

        // Recuperação: passado algum tempo sem ser atingido, a massa vai voltando
        public void recupera()
        {
            if (!Vivo) return;
            if (tempoSemDano < ESPERA_RECUPERACAO)
            {
                tempoSemDano++;
                return;
            }
            Massa += MassaMax * RECUPERACAO_POR_TICK;
            if (Massa > MassaMax) Massa = MassaMax;
        }
    }
}
