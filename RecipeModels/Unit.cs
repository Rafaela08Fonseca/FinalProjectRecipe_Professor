using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeModels
{
    public class Unit // Representa uma unidade de medida utilizada em uma receita  
    {
        public int Id { get; set; } // número inteiro que leva o id da unidade de medida
        public string Name { get; set; } // nome da unidade de medida

        public Unit() { } // construtor padrão  

        public Unit(int id, string name) // construtor com parâmetros   
        {
            Id = id; // atribui o valor do parâmetro id à propriedade Id
            Name = name; // atribui o valor do parâmetro name à propriedade Name    
        }
    }
}
