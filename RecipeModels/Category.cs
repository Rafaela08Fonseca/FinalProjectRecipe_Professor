using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeModels
{
    public class Category
    {
        public int Id { get; set; } // numero inteiro que leva o id da categoria
        public string Name { get; set; } // nome da categoria

        public Category() { } // construtor padrão

        public Category(int id, string name) // construtor com parâmetros
        {
            Id = id; // atribui o valor do parâmetro id à propriedade Id
            Name = name; // atribui o valor do parâmetro name à propriedade Name
        }
    }
}