namespace batalhaTanque
{
    class ParametrosGrupo
    {
        // Pontos (1–10). A soma destes quatro não pode passar do ORCAMENTO
        public int Velocidade = 7, Poder = 8, Visao = 7, AlcanceTiro = 6;
        public float Massa = 60;
        public float FatorAgrupamento = 1.0f, FatorPerseguicao = 1.0f, FatorFuga = 1.0f;
        public int N = 5;

        public const int ORCAMENTO = 30;
        public const float FORCA_MOTOR = 30;

        // Valores derivados (convertem pontos em píxeis)
        public float VelocidadeMax { get { return Velocidade * 0.3f; } }
        public float Aceleracao { get { return FORCA_MOTOR / Massa; } }   // CS05: a = F/m
        public float Resistencia { get { return Massa / 10; } }
        public float AlcanceVisaoPx { get { return Visao * 25; } }
        public float AlcanceTiroPx { get { return AlcanceTiro * 20; } }

        public int PontosUsados { get { return Velocidade + Poder + Visao + AlcanceTiro; } }

        // Cópia independente: o diálogo edita a cópia e só a aplica se carregar em OK
        public ParametrosGrupo Copia()
        {
            return (ParametrosGrupo)this.MemberwiseClone();
        }
    }
}
