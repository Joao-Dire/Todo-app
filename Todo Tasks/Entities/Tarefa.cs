using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Todo_Tasks.Entities
{
    internal class Tarefa
    {
        private int _id;
        private string _nome;
        private string _descricao;
        private bool _tarefaConcluida;


        public string Nome
        {
            get => _nome;
            set => _nome = ValidarNome(value);
        }
        
        public int Id
        {

        }

        public Tarefa(int id, string nome, string descricao)
        {
            _id = id;
            _nome = nome;
            _descricao = descricao;
        }

         public bool Concluir()
        {
            if (_tarefaConcluida == false)
            {
                _tarefaConcluida = true;
            }

            return _tarefaConcluida;
        }

        public bool Desconcluir()
        {
            if (!_tarefaConcluida)
            {
                _tarefaConcluida = false;
            }

            return _tarefaConcluida;
        }

        public static string ValidarNome(string nome)
        {
            if (string.IsNullOrEmpty(nome))
            {
                throw new ArgumentException("O nome da tarefa não pode ser vazio!");
            }

            return nome;
        }
    }
}
