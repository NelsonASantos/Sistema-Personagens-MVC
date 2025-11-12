namespace SistemaPersonagensMVC.Models
{
    public class Guerreiro : Personagem
    {
        public override int Poder => Nivel * 10;
        public override string Tipo => "Guerreiro";
    }
}
