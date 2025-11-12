namespace SistemaPersonagensMVC.Models
{
    public class Mago : Personagem
    {
        public override int Poder => Nivel * 8 + 20;
        public override string Tipo => "Mago";
    }
}
