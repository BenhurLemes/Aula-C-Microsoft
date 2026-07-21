namespace Alunos
{
     class Aluno
     {
        private string nome;
        private int[] notas = new int[5];

        public void setNome(string n){
            nome = n;
        }
        public string getNome()
        {
            return nome;
        }
        
        public void setNota()
        {
            Random rnd = new Random();
            for(int i = 0; i < 5; i++)
            {
                notas[i] = rnd.Next(1, 11);
            }
        }
        
        public int getNota(int n)
        {
            if (n > -1 && n < 5)
            {
                return notas[n];
            }
            return -1;
        }
    }
}