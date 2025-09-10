namespace DesafioPOO.Models
{
    // Classe abstrata - não pode ser instanciada
    public abstract class Smartphone
    {
        public string Numero { get; set; }

        public Smartphone(string numero)
        {
            Numero = numero;
        }

        public void Ligar()
        {
            Console.WriteLine("Realizando ligação...");
        }

        public void ReceberLigacao()
        {
            Console.WriteLine("Recebendo ligação...");
        }

        // Método abstrato - precisa ser implementado nas classes filhas
        public abstract void InstalarAplicativo(string nomeApp);
    }
}
