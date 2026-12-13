using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeModels
{
    public class Difficulty // Representa o nível de dificuldade de uma receita
    {
        public int Id { get; set; } //  numero inteiro que leva o id do nível de dificuldade
        public string Name { get; set; } // nome do nível de dificuldade (ex: Fácil, Médio, Difícil)

        public Difficulty() { } // construtor padrão

        public Difficulty(string name) //   construtor com parâmetros
        {
            Name = name; // atribui o valor do parâmetro name à propriedade Name
        }

        public Difficulty(int id, string name) // construtor com parâmetros 
        {
            Id = id; // atribui o valor do parâmetro id à propriedade Id    
            Name = name; // atribui o valor do parâmetro name à propriedade Name    
        }
    }
}
