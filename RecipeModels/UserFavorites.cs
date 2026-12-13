using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeModels
{
    public class UserFavorites //   Representa uma receita favorita de um usuário
    {
        public int Id { get; set; } //  número inteiro que leva o id da receita favorita
        public User User { get; set; } // referência ao usuário que favoritou a receita (associação com a classe User)  
        public Recipe Recipe { get; set; } // referência à receita que foi favoritada pelo usuário (associação com a classe Recipe) 

        public UserFavorites() { } // construtor padrão 

        public UserFavorites(int id, User user, Recipe recipe) //   construtor com parâmetros
        {
            Id = id; // atribui o valor do parâmetro id à propriedade Id
            User = user; // atribui o valor do parâmetro user à propriedade User    
            Recipe = recipe; // atribui o valor do parâmetro recipe à propriedade Recipe    
        }

        public UserFavorites(int id, Recipe recipe) //  construtor com parâmetros
        {
            Id = id; // atribui o valor do parâmetro id à propriedade Id
            Recipe = recipe; // atribui o valor do parâmetro recipe à propriedade Recipe    
        }

        public UserFavorites(int id, User user) //  construtor com parâmetros   
        {
            Id = id; // atribui o valor do parâmetro id à propriedade Id
            User = user; // atribui o valor do parâmetro user à propriedade User    
        }
    }
}