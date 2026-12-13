using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeModels
{
    public class RecipeIngredients // Representa a relação entre uma receita e um ingrediente, incluindo a quantidade e a unidade de medida do ingrediente utilizado na receita 
    {
        public int Id { get; set; } // número inteiro que leva o id da relação entre receita e ingrediente  
        public Ingredient Ingredient { get; set; } // referência ao ingrediente utilizado na receita (associação com a classe Ingredient)   
        public double Quantity { get; set; } // quantidade do ingrediente utilizado na receita (pode ser um valor numérico que indica a quantidade do ingrediente, como "2" ou "0,5")   
        public Unit Unit { get; set; } // referência à unidade de medida do ingrediente utilizado na receita (associação com a classe Unit) 
        public Recipe Recipe { get; set; } // referência à receita à qual o ingrediente pertence (associação com a classe Recipe)   

        public RecipeIngredients() { } // construtor padrão 

        public RecipeIngredients(int id, Ingredient ingredient, double quantity, Unit unit) // construtor com parâmetros
        {
            Id = id; // atribui o valor do parâmetro id à propriedade Id
            Ingredient = ingredient; // atribui o valor do parâmetro ingredient à propriedade Ingredient    
            Quantity = quantity; // atribui o valor do parâmetro quantity à propriedade Quantity    
            Unit = unit; // atribui o valor do parâmetro unit à propriedade Unit
        }

        public RecipeIngredients(int id, Ingredient ingredient, double quantity, Unit unit, Recipe recipe) // construtor com parâmetros
        {
            Id = id; //     atribui o valor do parâmetro id à propriedade Id
            Ingredient = ingredient; // atribui o valor do parâmetro ingredient à propriedade Ingredient    
            Quantity = quantity; // atribui o valor do parâmetro quantity à propriedade Quantity    
            Unit = unit; // atribui o valor do parâmetro unit à propriedade Unit    
            Recipe = recipe; // atribui o valor do parâmetro recipe à propriedade Recipe    
        }
    }
}