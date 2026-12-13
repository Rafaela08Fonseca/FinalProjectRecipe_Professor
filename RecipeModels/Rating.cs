using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeModels
{
    public class Rating // Representa uma avaliação feita por um usuário em uma receita
    {
        public int Id { get; set; } // número inteiro que leva o id da avaliação
        public double Value { get; set; } // valor da avaliação feita pelo usuário (pode ser uma nota de 1 a 5, por exemplo)    
        public User User { get; set; } //   referência ao usuário que fez a avaliação (associação com a classe User)
        public Recipe Recipe { get; set; } // referência à receita à qual a avaliação pertence (associação com a classe Recipe) 

        public Rating() { } // construtor padrão    

        public Rating(int id, double value) //   construtor com parâmetros  
        {
            Id = id; // atribui o valor do parâmetro id à propriedade Id
            Value = value; // atribui o valor do parâmetro value à propriedade Value
        }

        public Rating(int id, double value, User user, Recipe recipe) //    construtor com parâmetros   
        {
            Id = id; // atribui o valor do parâmetro id à propriedade Id
            Value = value; // atribui o valor do parâmetro value à propriedade Value    
            User = user; // atribui o valor do parâmetro user à propriedade User    
            Recipe = recipe; // atribui o valor do parâmetro recipe à propriedade Recipe    
        }

        public Rating(int id, double value, Recipe recipe) //   construtor com parâmetros   
        {
            Id = id; // atribui o valor do parâmetro id à propriedade Id
            Value = value; // atribui o valor do parâmetro value à propriedade Value    
            Recipe = recipe; // atribui o valor do parâmetro recipe à propriedade Recipe    
        }

        public Rating(int id, double value, User user) //   construtor com parâmetros   
        {
            Id = id; //     atribui o valor do parâmetro id à propriedade Id    
            Value = value; //   atribui o valor do parâmetro value à propriedade Value  
            User = user; //     atribui o valor do parâmetro user à propriedade User    
        }
    }
}