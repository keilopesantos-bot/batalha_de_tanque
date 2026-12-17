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
    }
}
