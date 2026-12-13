using System;
using System.Collections.Generic;
using System.Text;


namespace RecipeModels
{
    public class Ingredient // Representa um ingrediente utilizado em uma receita
    {
        public int Id { get; set; } // número inteiro que leva o id do ingrediente
        public string Name { get; set; } // nome do ingrediente utilizado na receita

        public Ingredient() { } // construtor padrão    

        public Ingredient(int id, string name) //   construtor com parâmetros
        {
            Id = id; // atribui o valor do parâmetro id à propriedade Id    
            Name = name; // atribui o valor do parâmetro name à propriedade Name    
        }
    }
}
